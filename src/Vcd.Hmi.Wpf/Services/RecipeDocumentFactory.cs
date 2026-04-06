using System.Collections.ObjectModel;
using System.Linq;
using Vcd.Contracts.Define;
using Vcd.Contracts.Recipe;

namespace Vcd.Hmi.Wpf.Services;

public static class RecipeDocumentFactory
{
  public static EquipmentRecipeDocument CreateNew(string displayName = "New recipe")
  {
    var doc = new EquipmentRecipeDocument
    {
      DisplayName = displayName,
    };

    foreach (MotionAxisDescriptor axis in EqpDefine.MotionAxes)
    {
      doc.Motor.Axes.Add(
          new MotorAxisRecipeEntry
          {
            AxisBufferIndex = axis.AxisBufferIndex,
            AxisDisplayName = AxisUiLabel(axis.AxisBufferIndex, axis.MotionName),
            Positions = new ObservableCollection<MotorPositionEntry>(),
          });
    }

    return doc;
  }

  public static string AxisUiLabel(int axisBufferIndex, string motionName) =>
      axisBufferIndex switch
      {
        EqpDefine.Axis_LowerChamberZ => "Chamber Z1",
        EqpDefine.Axis_UpperChamberZ => "Chamber Z2",
        EqpDefine.Axis_StageU => "Stage U",
        EqpDefine.Axis_StageV => "Stage V",
        EqpDefine.Axis_StageW => "Stage W",
        _ => motionName,
      };

  /// <summary>Ensures all registered axes exist (for older JSON files).</summary>
  public static void EnsureAllAxes(EquipmentRecipeDocument doc)
  {
    var existing = doc.Motor.Axes.Select(a => a.AxisBufferIndex).ToHashSet();
    foreach (MotionAxisDescriptor axis in EqpDefine.MotionAxes)
    {
      if (existing.Contains(axis.AxisBufferIndex))
        continue;
      doc.Motor.Axes.Add(
          new MotorAxisRecipeEntry
          {
            AxisBufferIndex = axis.AxisBufferIndex,
            AxisDisplayName = AxisUiLabel(axis.AxisBufferIndex, axis.MotionName),
            Positions = new ObservableCollection<MotorPositionEntry>(),
          });
    }

    List<MotorAxisRecipeEntry> sorted = doc.Motor.Axes.OrderBy(a => a.AxisBufferIndex).ToList();
    doc.Motor.Axes.Clear();
    foreach (MotorAxisRecipeEntry a in sorted)
      doc.Motor.Axes.Add(a);
  }
}
