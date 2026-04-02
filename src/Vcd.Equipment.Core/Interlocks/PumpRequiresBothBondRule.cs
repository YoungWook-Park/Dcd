namespace Vcd.Equipment.Core.Interlocks;

/// <summary>
/// SPEC: pump request only when both chambers at bond (+ E-stop, door, air).
/// </summary>
public sealed class PumpRequiresBothBondRule : IInterlockRule
{
  public string RuleId => "PumpRequiresBothBond";

  public InterlockResult Evaluate(
      MotionIntent intent,
      EquipmentSnapshot snapshot,
      InterlockLimits limits)
  {
    if (intent.Kind != MotionIntentKind.VacuumPumpRequest)
      return InterlockResult.Ok();

    if (!snapshot.EStopOk)
      return InterlockResult.Block(RuleId, "E-stop not OK.");

    if (!snapshot.DoorClosed)
      return InterlockResult.Block(RuleId, "Door not closed.");

    if (!snapshot.AirSupplyOk)
      return InterlockResult.Block(RuleId, "Air supply not OK.");

    if (!snapshot.LowerAtBond || !snapshot.UpperAtBond)
    {
      return InterlockResult.Block(
          RuleId,
          "Both chambers must be at bond for vacuum pump request.");
    }

    return InterlockResult.Ok();
  }
}
