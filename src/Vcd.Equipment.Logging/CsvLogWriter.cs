namespace Vcd.Equipment.Logging;

/// <summary>
/// Append-only daily CSV: <c>yyyy-MM-dd.csv</c>, header per SPEC_Logging_Csv.
/// </summary>
public sealed class CsvLogWriter : IDisposable
{
  private const string Header = "Timestamp,Level,BlockName,Message";

  private readonly string _logDirectory;
  private readonly object _sync = new();
  private StreamWriter? _writer;
  private string? _openUtcDate;

  public CsvLogWriter(string logDirectory)
  {
    _logDirectory = logDirectory;
    Directory.CreateDirectory(_logDirectory);
  }

  public void Write(CsvLogLevel level, string blockName, string message) =>
      Write(level.ToString(), blockName, message);

  public void Write(string level, string blockName, string message)
  {
    string utcDate = DateTime.UtcNow.ToString("yyyy-MM-dd", null);
    string timestamp = DateTime.UtcNow.ToString("O", null);
    string line = CsvRfc4180.BuildLine(timestamp, level, blockName, message);

    lock (_sync)
    {
      EnsureWriterForUtcDate(utcDate);
      _writer!.WriteLine(line);
      _writer.Flush();
    }
  }

  private void EnsureWriterForUtcDate(string utcDate)
  {
    if (_openUtcDate == utcDate && _writer is not null)
      return;

    _writer?.Dispose();
    _openUtcDate = utcDate;
    string path = Path.Combine(_logDirectory, $"{utcDate}.csv");
    bool newFile = !File.Exists(path);
    _writer = new StreamWriter(path, append: true);
    if (newFile)
      _writer.WriteLine(Header);
  }

  public void Dispose()
  {
    lock (_sync)
    {
      _writer?.Dispose();
      _writer = null;
      _openUtcDate = null;
    }
  }
}
