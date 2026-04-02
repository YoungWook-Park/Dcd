namespace Vcd.Contracts.Define;

/// <summary>
/// Sequence graph definition ids. Values must match the <c>"id"</c> field in each <c>*.json</c> under <c>sequences/</c>.
/// </summary>
public static class SequenceDef
{
  public const string AutoMain = "AutoMain";

  public const string Semi_LoadAndBond = "Semi_LoadAndBond";

  /// <summary>Registered step ids; must match JSON <c>step</c> node <c>id</c> and <c>ISequenceStep.Id</c>.</summary>
  public const string Step_PreFlightChecks = "Step_PreFlightChecks";

  public const string Step_NoOp = "Step_NoOp";

  /// <summary>Sample manual definition (PLC domain). Add ids here when adding JSON under <c>sequences/manual/</c>.</summary>
  public const string Manual_NoOp = "Manual_NoOp";

  /// <summary>Motor manual: stop (graph stub uses <see cref="Step_NoOp"/> until motion step exists).</summary>
  public const string Manual_Stop = "Manual_Stop";

  /// <summary>Motor manual: absolute move (stub graph).</summary>
  public const string Manual_AbsMove = "Manual_AbsMove";

  /// <summary>Motor manual: jog move (stub graph).</summary>
  public const string Manual_JogMove = "Manual_JogMove";

  /// <summary>Motor manual: home (stub graph).</summary>
  public const string Manual_Home = "Manual_Home";

  /// <summary>Motor manual: incremental move (stub graph).</summary>
  public const string Manual_IncMove = "Manual_IncMove";
}
