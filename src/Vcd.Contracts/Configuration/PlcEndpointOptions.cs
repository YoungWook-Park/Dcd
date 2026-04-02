namespace Vcd.Contracts.Configuration;

/// <summary>TCP endpoint and poll timing for PLC map exchange.</summary>
public sealed class PlcEndpointOptions
{
  public const string SectionName = "Plc";

  public string Host { get; set; } = "127.0.0.1";

  public int Port { get; set; } = 5000;

  /// <summary>Poll interval for map read (ms); SPEC suggests 50–200.</summary>
  public int PollIntervalMs { get; set; } = 100;

  public int ConnectTimeoutMs { get; set; } = 5000;

  /// <summary>Use in-process PLC map simulator (no TCP).</summary>
  public bool UseSimulator { get; set; } = true;
}
