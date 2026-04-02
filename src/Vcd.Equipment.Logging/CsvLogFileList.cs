namespace Vcd.Equipment.Logging;

public static class CsvLogFileList
{
  /// <summary>CSV files under <paramref name="logDirectory"/>, newest first.</summary>
  public static IReadOnlyList<string> ListNewestFirst(string logDirectory)
  {
    if (!Directory.Exists(logDirectory))
      return Array.Empty<string>();

    return Directory.GetFiles(logDirectory, "*.csv")
        .OrderByDescending(f => File.GetLastWriteTimeUtc(f))
        .ToList();
  }
}
