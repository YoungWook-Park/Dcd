namespace Vcd.Contracts.Configuration;

/// <summary>CSV log retention (SPEC_Logging_Csv; max 14 days).</summary>
public sealed class LoggingOptions
{
  public const string SectionName = "Logging";

  /// <summary>Days to keep daily CSV files (clamped to 1–14).</summary>
  public int LogRetentionDays { get; set; } = 14;
}
