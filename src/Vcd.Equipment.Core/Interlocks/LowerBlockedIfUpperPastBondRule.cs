namespace Vcd.Equipment.Core.Interlocks;

/// <summary>
/// SPEC: if upper Z is past recipe limit, block lower chamber Z move.
/// Skips when <see cref="EquipmentSnapshot.UpperChamberZ_mm"/> is null (no data).
/// </summary>
public sealed class LowerBlockedIfUpperPastBondRule : IInterlockRule
{
  public string RuleId => "LowerBlockedIfUpperPastBond";

  public InterlockResult Evaluate(
      MotionIntent intent,
      EquipmentSnapshot snapshot,
      InterlockLimits limits)
  {
    if (intent.Kind != MotionIntentKind.ChamberLowerZMove)
      return InterlockResult.Ok();

    if (!snapshot.UpperChamberZ_mm.HasValue)
      return InterlockResult.Ok();

    double upperZ = snapshot.UpperChamberZ_mm.Value;
    if (upperZ > limits.UpperBondLimitMm)
    {
      return InterlockResult.Block(
          RuleId,
          $"Upper chamber Z ({upperZ} mm) exceeds bond limit ({limits.UpperBondLimitMm} mm).");
    }

    return InterlockResult.Ok();
  }
}
