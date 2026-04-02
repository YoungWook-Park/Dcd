namespace Vcd.Equipment.Core.Interlocks;

/// <summary>Runs registered rules in order; first block wins.</summary>
public sealed class InterlockService
{
  private readonly IReadOnlyList<IInterlockRule> _rules;

  public InterlockService(IEnumerable<IInterlockRule> rules)
  {
    _rules = rules.ToList();
  }

  public static InterlockService CreateDefault() =>
      new(
      [
        new PumpRequiresBothBondRule(),
        new LowerBlockedIfUpperPastBondRule(),
        new MoveRequiresAtmosphericOrSafeRule(),
      ]);

  /// <param name="limits">
  /// Omit (default struct) to use <see cref="InterlockLimits.Default"/>.
  /// </param>
  public InterlockResult Evaluate(
      MotionIntent intent,
      EquipmentSnapshot snapshot,
      InterlockLimits limits = default)
  {
    InterlockLimits lim = IsUnset(limits) ? InterlockLimits.Default : limits;

    foreach (IInterlockRule rule in _rules)
    {
      InterlockResult r = rule.Evaluate(intent, snapshot, lim);
      if (!r.IsAllowed)
        return r;
    }

    return InterlockResult.Ok();
  }

  private static bool IsUnset(InterlockLimits limits) =>
      limits.UpperBondLimitMm == 0 && limits.AtmosphericPressureMin_kPa_x100 == 0;
}
