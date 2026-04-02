namespace Vcd.Contracts.Define;

/// <summary>
/// Equipment / motion axis ids and display names (single source for HMI combo, teach grid, etc.).
/// </summary>
public static class EqpDefine
{
  public const int Axis_LowerChamberZ = 0;

  public const int Axis_UpperChamberZ = 1;

  public const int Axis_StageU = 2;

  public const int Axis_StageV = 3;

  public const int Axis_StageW = 4;

  /// <summary>Registered motion axes: buffer index equals axis index (per machine map).</summary>
  public static IReadOnlyList<MotionAxisDescriptor> MotionAxes { get; } =
      new MotionAxisDescriptor[]
      {
        new(Axis_LowerChamberZ, "LowerChamberZ"),
        new(Axis_UpperChamberZ, "UpperChamberZ"),
        new(Axis_StageU, "Stage_U"),
        new(Axis_StageV, "Stage_V"),
        new(Axis_StageW, "Stage_W"),
      };
}

/// <param name="AxisBufferIndex">ACS axis and program buffer index (same mapping).</param>
/// <param name="MotionName">Short motion / mechanical name for UI.</param>
/// <remarks>Reference type so <see cref="System.Windows.Controls.ComboBox"/> <c>SelectedItem</c> matches list instances.</remarks>
public sealed record MotionAxisDescriptor(int AxisBufferIndex, string MotionName)
{
  /// <summary>Combo/list label: <c>0: LowerChamberZ</c> style.</summary>
  public string ComboDisplay => $"{AxisBufferIndex}: {MotionName}";
}
