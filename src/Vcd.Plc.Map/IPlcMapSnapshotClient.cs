namespace Vcd.Plc.Map;

/// <summary>Abstraction for fixed-length map exchange (in-memory or TCP later).</summary>
public interface IPlcMapSnapshotClient
{
  void ApplyWpfOutputs(PlcMapState wpf);

  void Poll();

  byte[] GetSerializedFrame();
}
