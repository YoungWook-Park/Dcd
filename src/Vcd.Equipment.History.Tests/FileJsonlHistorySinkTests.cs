using System.Text.Json;
using Vcd.Equipment.History;

namespace Vcd.Equipment.History.Tests;

public class FileJsonlHistorySinkTests
{
  [Fact]
  public async Task Append_writes_valid_json_line()
  {
    string path = Path.Combine(Path.GetTempPath(), "vcd_hist_" + Guid.NewGuid().ToString("N") + ".jsonl");
    try
    {
      using (var sink = new FileJsonlHistorySink(path))
      {
        await sink.WriteAsync(
            new LaminationSampleRecord(
                DateTimeOffset.Parse("2026-03-31T12:00:00Z"),
                99.5,
                true,
                true,
                false,
                7));
      }

      string line = await File.ReadAllTextAsync(path);
      LaminationSampleRecord? r = JsonSerializer.Deserialize<LaminationSampleRecord>(line.Trim());
      Assert.NotNull(r);
      Assert.Equal(99.5, r!.ChamberKpa);
      Assert.Equal(7, r.RecipeId);
    }
    finally
    {
      try
      {
        File.Delete(path);
      }
      catch
      {
      }
    }
  }
}
