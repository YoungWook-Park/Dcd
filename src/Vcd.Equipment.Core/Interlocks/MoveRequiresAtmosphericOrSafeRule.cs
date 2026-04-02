namespace Vcd.Equipment.Core.Interlocks;

/// <summary>
/// SPEC: chamber Z moves require atmospheric DI or pressure above minimum.
/// </summary>
public sealed class MoveRequiresAtmosphericOrSafeRule : IInterlockRule
{
  public string RuleId => "MoveRequiresAtmosphericOrSafe";

  public InterlockResult Evaluate(
      MotionIntent intent,
      EquipmentSnapshot snapshot,
      InterlockLimits limits)
  {
    if (intent.Kind is not MotionIntentKind.ChamberLowerZMove
        and not MotionIntentKind.ChamberUpperZMove)
      return InterlockResult.Ok();

    if (snapshot.AtAtmospheric)
      return InterlockResult.Ok();

    if (snapshot.ChamberPressure_kPa_x100 >= limits.AtmosphericPressureMin_kPa_x100)
      return InterlockResult.Ok();

    return InterlockResult.Block(
        RuleId,
        "Chamber must be at atmospheric pressure (or above minimum) before Z move.");
  }
}
