namespace Vcd.Equipment.Logging.Tests;

public class CsvLogWriterTests : IDisposable
{
  private readonly string _dir;

  public CsvLogWriterTests()
  {
    _dir = Path.Combine(Path.GetTempPath(), "vcd_csvw_" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(_dir);
  }

  [Fact]
  public void First_write_emits_header()
  {
    using (var w = new CsvLogWriter(_dir))
      w.Write(CsvLogLevel.Information, "Block", "Hello");

    string file = Path.Combine(_dir, DateTime.UtcNow.ToString("yyyy-MM-dd") + ".csv");
    Assert.True(File.Exists(file));
    string[] lines = File.ReadAllLines(file);
    Assert.True(lines.Length >= 2);
    Assert.Equal("Timestamp,Level,BlockName,Message", lines[0]);
    Assert.Contains("Information", lines[1], StringComparison.Ordinal);
    Assert.Contains("Block", lines[1], StringComparison.Ordinal);
    Assert.Contains("Hello", lines[1], StringComparison.Ordinal);
  }

  public void Dispose()
  {
    try
    {
      Directory.Delete(_dir, true);
    }
    catch
    {
    }
  }
}
