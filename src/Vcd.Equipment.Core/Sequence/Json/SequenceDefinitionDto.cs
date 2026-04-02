using System.Text.Json.Serialization;

namespace Vcd.Equipment.Core.Sequence.Json;

public sealed class SequenceDefinitionDto
{
  [JsonPropertyName("id")]
  public string? Id { get; set; }

  [JsonPropertyName("root")]
  public GraphNodeDto? Root { get; set; }
}
