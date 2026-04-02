using System.Text.Json.Serialization;

namespace Vcd.Equipment.Core.Sequence.Json;

public sealed class GraphNodeDto
{
  [JsonPropertyName("type")]
  public string? Type { get; set; }

  [JsonPropertyName("id")]
  public string? Id { get; set; }

  [JsonPropertyName("children")]
  public List<GraphNodeDto>? Children { get; set; }
}
