namespace Vcd.Equipment.Logging;

/// <summary>Deletes CSV daily files older than retention (SPEC_Logging_Csv §3).</summary>
public static class LogRetentionCleanup
{
  public const int MaxRetentionDays = 14;

  public static int ClampRetentionDays(int requested) =>
      Math.Clamp(requested, 1, MaxRetentionDays);

  /// <summary>
  /// Removes <c>yyyy-MM-dd.csv</c> when parsed date is before cutoff, or any
  /// <c>*.csv</c> when <see cref="File.GetLastWriteTimeUtc"/> is before cutoff.
  /// </summary>
  public static void Run(string logDirectory, int retentionDays)
  {
    if (!Directory.Exists(logDirectory))
      return;

    int days = ClampRetentionDays(retentionDays);
    DateTime cutoffUtc = DateTime.UtcNow.Date.AddDays(-days);

    foreach (string file in Directory.GetFiles(logDirectory, "*.csv"))
    {
      if (ShouldDelete(file, cutoffUtc))
      {
        try
        {
          File.Delete(file);
        }
        catch
        {
          // caller may log; cleanup is best-effort
        }
      }
    }
  }

  private static bool ShouldDelete(string filePath, DateTime cutoffUtc)
  {
    string name = Path.GetFileNameWithoutExtension(filePath);
    if (DateTime.TryParseExact(
            name,
            "yyyy-MM-dd",
            System.Globalization.CultureInfo.InvariantCulture,
            System.Globalization.DateTimeStyles.AssumeUniversal
            | System.Globalization.DateTimeStyles.AdjustToUniversal,
            out DateTime fileDay))
    {
      return fileDay.Date < cutoffUtc;
    }

    return File.GetLastWriteTimeUtc(filePath) < cutoffUtc;
  }
}
