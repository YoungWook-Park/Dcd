using Vcd.Equipment.Core;
using Vcd.Equipment.Core.Sequence;

namespace Vcd.Hmi.Wpf.Services;

public sealed class WpfSequenceEnvironment : ISequenceEnvironment
{
  private readonly HmiPlcService _plc;
  private readonly Func<bool> _isConnected;

  public WpfSequenceEnvironment(HmiPlcService plc, Func<bool> isConnected)
  {
    _plc = plc;
    _isConnected = isConnected;
  }

  public bool IsPlcConnected => _isConnected();

  public EquipmentSnapshot GetEquipmentSnapshot() => _plc.Snapshot;
}
