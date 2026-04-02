namespace Vcd.Plc.Map;

/// <summary>In-process PLC map: merge WPF outputs, run simulator, expose frame.</summary>
public sealed class InMemoryPlcMapBroker : IPlcMapSnapshotClient
{
  private readonly PlcSimulator _sim = new();
  private readonly PlcMapState _state;
  private uint _sequence;

  public InMemoryPlcMapBroker(PlcMapState? initial = null)
  {
    _state = initial ?? PlcMapState.CreateBenchDefaults();
  }

  public PlcMapState State => _state;

  public void ApplyWpfOutputs(PlcMapState wpf)
  {
    PlcMapMerge.CopyWpfOutputs(wpf, _state);
  }

  public void Poll()
  {
    _sim.Step(_state);
  }

  public byte[] GetSerializedFrame()
  {
    return PlcMapSerializer.Serialize(_state, ++_sequence);
  }
}
