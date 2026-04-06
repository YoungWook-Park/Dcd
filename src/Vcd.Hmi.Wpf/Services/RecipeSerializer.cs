using System.Collections.ObjectModel;
using System.Text.Json;
using System.Text.Json.Serialization;
using Vcd.Contracts.Recipe;

namespace Vcd.Hmi.Wpf.Services;

public static class RecipeSerializer
{
  private static readonly JsonSerializerOptions Options = new()
  {
    WriteIndented = true,
    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
  };

  public static string Serialize(EquipmentRecipeDocument doc) =>
      JsonSerializer.Serialize(doc, Options);

  public static EquipmentRecipeDocument Deserialize(string json)
  {
    var doc = JsonSerializer.Deserialize<EquipmentRecipeDocument>(json, Options)
              ?? throw new InvalidOperationException("Invalid recipe JSON.");
    doc.Motor ??= new MotorRecipeBundle();
    doc.Robot ??= new RobotRecipeBundle();
    doc.Plc ??= new PlcRecipeBundle();
    doc.Sequence ??= new SequenceRecipeBundle();
    doc.Motor.Axes ??= new ObservableCollection<MotorAxisRecipeEntry>();
    doc.Robot.Items ??= new ObservableCollection<string>();
    doc.Plc.Items ??= new ObservableCollection<string>();
    foreach (MotorAxisRecipeEntry axis in doc.Motor.Axes)
      axis.Positions ??= new ObservableCollection<MotorPositionEntry>();
    RecipeDocumentFactory.EnsureAllAxes(doc);
    return doc;
  }

  public static EquipmentRecipeDocument Clone(EquipmentRecipeDocument src) =>
      Deserialize(Serialize(src));
}
