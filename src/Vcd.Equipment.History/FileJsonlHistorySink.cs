using System.Text.Json;

namespace Vcd.Equipment.History;

/// <summary>Interim file store: one JSON object per line.</summary>
public sealed class FileJsonlHistorySink : IHistorySink, IDisposable
{
  private static readonly JsonSerializerOptions JsonOptions = new()
  {
    WriteIndented = false,
  };

  private readonly string _filePath;
  private readonly SemaphoreSlim _lock = new(1, 1);

  public FileJsonlHistorySink(string filePath)
  {
    _filePath = filePath;
    string? dir = Path.GetDirectoryName(_filePath);
    if (!string.IsNullOrEmpty(dir))
      Directory.CreateDirectory(dir);
  }

  public async ValueTask WriteAsync(
      LaminationSampleRecord sample,
      CancellationToken cancellationToken = default)
  {
    await _lock.WaitAsync(cancellationToken).ConfigureAwait(false);
    try
    {
      string line = JsonSerializer.Serialize(sample, JsonOptions) + Environment.NewLine;
      await File.AppendAllTextAsync(_filePath, line, cancellationToken).ConfigureAwait(false);
    }
    finally
    {
      _lock.Release();
    }
  }

  public void Dispose() => _lock.Dispose();
}
