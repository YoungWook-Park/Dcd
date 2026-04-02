namespace Vcd.Equipment.Core.Interlocks;

public interface IInterlockRule
{
  string RuleId { get; }

  InterlockResult Evaluate(
      MotionIntent intent,
      EquipmentSnapshot snapshot,
      InterlockLimits limits);
}
