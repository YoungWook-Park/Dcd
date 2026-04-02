namespace Vcd.Motion.SpiiPlus;

/// <summary>Connect/job timeouts for SPiiPlus gateway (SPEC_Motion_SpiiPlus).</summary>
public sealed class MotionOptions
{
  public TimeSpan ConnectTimeout { get; set; } = TimeSpan.FromSeconds(5);

  public TimeSpan DefaultJobTimeout { get; set; } = TimeSpan.FromSeconds(30);

  public int AxisCount { get; set; } = 8;

  /// <summary>PC→ACS global array length (e.g. REAL(64) / INT(64)); SPEC §9.</summary>
  public int GlobalArrayLength { get; set; } = 64;
}
