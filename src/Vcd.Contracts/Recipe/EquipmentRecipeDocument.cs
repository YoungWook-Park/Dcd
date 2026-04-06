using System.Collections.ObjectModel;

namespace Vcd.Contracts.Recipe;

/// <summary>Root equipment recipe file (JSON on disk).</summary>
public sealed class EquipmentRecipeDocument
{
  public const int CurrentSchemaVersion = 1;

  public int SchemaVersion { get; set; } = CurrentSchemaVersion;

  public string DisplayName { get; set; } = "";

  public MotorRecipeBundle Motor { get; set; } = new();

  public RobotRecipeBundle Robot { get; set; } = new();

  public PlcRecipeBundle Plc { get; set; } = new();

  public SequenceRecipeBundle Sequence { get; set; } = new();
}

public sealed class MotorRecipeBundle
{
  public ObservableCollection<MotorAxisRecipeEntry> Axes { get; set; } = new();
}

public sealed class MotorAxisRecipeEntry
{
  public int AxisBufferIndex { get; set; }

  public string AxisDisplayName { get; set; } = "";

  public ObservableCollection<MotorPositionEntry> Positions { get; set; } = new();
}

public sealed class MotorPositionEntry
{
  public string PositionName { get; set; } = "";

  public double TargetPosition { get; set; }

  public double Velocity { get; set; }

  public double Accel { get; set; }

  public double Decel { get; set; }

  public double Jerk { get; set; }
}

public sealed class RobotRecipeBundle
{
  public string Note { get; set; } = "";

  public ObservableCollection<string> Items { get; set; } = new();
}

public sealed class PlcRecipeBundle
{
  public string Note { get; set; } = "";

  public ObservableCollection<string> Items { get; set; } = new();
}

public sealed class SequenceRecipeBundle
{
  public bool SkipDelamination { get; set; }
}
