namespace Vcd.Equipment.Core.Interlocks;

/// <summary>Recipe- or config-driven thresholds for interlock rules.</summary>
public readonly record struct InterlockLimits(
  double UpperBondLimitMm,
  ushort AtmosphericPressureMin_kPa_x100)
{
  /// <summary>
  /// Default: no upper-Z clash limit; ~100 kPa×100 for “vented enough”.
  /// </summary>
  public static InterlockLimits Default => new(
      UpperBondLimitMm: double.PositiveInfinity,
      AtmosphericPressureMin_kPa_x100: 10_000);
}
