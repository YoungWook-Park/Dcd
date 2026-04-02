using Vcd.Contracts.Configuration;

namespace Vcd.Equipment.History;

public static class HistorySinkFactory
{
  public static IHistorySink Create(HistoryOptions options)
  {
    var parts = new List<IHistorySink>();
    string jsonlPath = string.IsNullOrWhiteSpace(options.FileSamplePath)
        ? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Vcd",
            "history_samples.jsonl")
        : options.FileSamplePath!;

    parts.Add(new FileJsonlHistorySink(jsonlPath));

    if (!string.IsNullOrWhiteSpace(options.MongoConnectionString))
    {
      parts.Add(
          new MongoHistorySink(
              options.MongoConnectionString,
              options.DatabaseName,
              options.CollectionName));
    }

    return parts.Count == 1 ? parts[0] : new CompositeHistorySink(parts.ToArray());
  }
}
