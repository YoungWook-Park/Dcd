namespace Vcd.Contracts.Configuration;

/// <summary>Motion timeouts shown on Device screen (SPEC_UI_Hmi §6).</summary>
public sealed class MotionUiOptions
{
  public const string SectionName = "Motion";

  public int ConnectTimeoutMs { get; set; } = 5000;

  public int JobTimeoutMs { get; set; } = 30000;

  /// <summary>When true, HMI uses ACS SPiiPlus .NET with OpenCommSimulator. When false, in-memory stub gateway.</summary>
  public bool UseSpiiPlusSimulator { get; set; } = true;
}
