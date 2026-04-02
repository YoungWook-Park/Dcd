namespace Vcd.Equipment.Logging.Tests;

public class LogRetentionCleanupTests
{
  [Fact]
  public void ClampRetentionDays_caps_at_14()
  {
    Assert.Equal(14, LogRetentionCleanup.ClampRetentionDays(99));
    Assert.Equal(1, LogRetentionCleanup.ClampRetentionDays(0));
    Assert.Equal(7, LogRetentionCleanup.ClampRetentionDays(7));
  }

  [Fact]
  public void Run_deletes_old_daily_named_files()
  {
    string dir = Path.Combine(Path.GetTempPath(), "vcd_log_" + Guid.NewGuid().ToString("N"));
    Directory.CreateDirectory(dir);
    try
    {
      string old = Path.Combine(dir, "2000-01-01.csv");
      File.WriteAllText(old, "x");
      string today = Path.Combine(
          dir,
          DateTime.UtcNow.ToString("yyyy-MM-dd") + ".csv");
      File.WriteAllText(today, "y");

      LogRetentionCleanup.Run(dir, 14);

      Assert.False(File.Exists(old));
      Assert.True(File.Exists(today));
    }
    finally
    {
      try
      {
        Directory.Delete(dir, true);
      }
      catch
      {
      }
    }
  }
}
