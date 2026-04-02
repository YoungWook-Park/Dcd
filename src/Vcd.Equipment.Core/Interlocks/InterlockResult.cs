namespace Vcd.Equipment.Core.Interlocks;

public readonly record struct InterlockResult(
  bool IsAllowed,
  string? Reason,
  string? BlockingRuleId)
{
  public static InterlockResult Ok() => new(true, null, null);

  public static InterlockResult Block(string ruleId, string reason) =>
      new(false, reason, ruleId);
}
