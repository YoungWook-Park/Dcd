namespace Vcd.Contracts.Configuration;

/// <summary>2 s lamination sampling to Mongo or file (ROADMAP Phase 7).</summary>
public sealed class HistoryOptions
{
  public const string SectionName = "History";

  /// <summary>Master switch for the dispatcher sampler.</summary>
  public bool Enabled { get; set; }

  public int SamplingIntervalMs { get; set; } = 2000;

  /// <summary>Empty or null → JSONL file sink only.</summary>
  public string? MongoConnectionString { get; set; }

  public string DatabaseName { get; set; } = "vcd";

  public string CollectionName { get; set; } = "lamination_samples";

  /// <summary>Optional override for JSONL path; default: LocalAppData\Vcd\history_samples.jsonl</summary>
  public string? FileSamplePath { get; set; }
}
