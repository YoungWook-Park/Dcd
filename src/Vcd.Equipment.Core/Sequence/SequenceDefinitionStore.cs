using System.Text.Json;
using Vcd.Equipment.Core.Sequence.Json;

namespace Vcd.Equipment.Core.Sequence;

public sealed class SequenceDefinitionStore
{
  private static readonly JsonSerializerOptions JsonOptions = new()
  {
    PropertyNameCaseInsensitive = true,
    ReadCommentHandling = JsonCommentHandling.Skip,
    AllowTrailingCommas = true,
  };

  private readonly Dictionary<string, GraphNodeDto> _roots =
      new(StringComparer.OrdinalIgnoreCase);

  public static SequenceDefinitionStore LoadDirectory(string rootPath)
  {
    if (!Directory.Exists(rootPath))
      throw new DirectoryNotFoundException(rootPath);

    var store = new SequenceDefinitionStore();
    foreach (string file in Directory.EnumerateFiles(
                 rootPath, "*.json", SearchOption.AllDirectories))
      store.AddFile(file);

    return store;
  }

  public void AddFile(string filePath)
  {
    string json = File.ReadAllText(filePath);
    SequenceDefinitionDto? def =
        JsonSerializer.Deserialize<SequenceDefinitionDto>(json, JsonOptions);
    if (string.IsNullOrWhiteSpace(def?.Id) || def.Root is null)
    {
      throw new InvalidDataException(
          $"Invalid sequence file (missing id or root): {filePath}");
    }

    if (!_roots.TryAdd(def.Id, def.Root))
      throw new InvalidOperationException($"Duplicate sequence id: {def.Id}");
  }

  public bool TryGetRoot(string definitionId, out GraphNodeDto? root) =>
      _roots.TryGetValue(definitionId, out root);

  public GraphNodeDto GetRootRequired(string definitionId)
  {
    if (!TryGetRoot(definitionId, out GraphNodeDto? root) || root is null)
      throw new KeyNotFoundException($"Unknown sequence definition: {definitionId}");
    return root;
  }
}
