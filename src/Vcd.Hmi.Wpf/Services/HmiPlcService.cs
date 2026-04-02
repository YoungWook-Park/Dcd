using System.Windows.Threading;
using Vcd.Equipment.Core;
using Vcd.Plc.Map;

namespace Vcd.Hmi.Wpf.Services;

/// <summary>In-process PLC sim tick + WPF DO scratch (SPEC_Control_IO).</summary>
public sealed class HmiPlcService : IDisposable
{
  private readonly DispatcherTimer _timer;

  public HmiPlcService(TimeSpan pollInterval)
  {
    PlcMapState init = PlcMapState.CreateBenchDefaults();
    PlcMapStateHelpers.SetBit(init.BitBytes, PlcBits.DI_LowStageVacSensor, true);
    PlcMapStateHelpers.SetBit(init.BitBytes, PlcBits.DI_HighStageVacSensor, true);
    Broker = new InMemoryPlcMapBroker(init);
    init.BitBytes.AsSpan(3, 3).CopyTo(WpfScratch.BitBytes.AsSpan(3, 3));

    _timer = new DispatcherTimer { Interval = pollInterval };
    _timer.Tick += (_, _) => Step();
    _timer.Start();
  }

  public InMemoryPlcMapBroker Broker { get; }

  /// <summary>WPF-owned DO bytes merged each poll.</summary>
  public PlcMapState WpfScratch { get; } = new();

  public event EventHandler? Tick;

  public EquipmentSnapshot Snapshot =>
      EquipmentSnapshotFactory.FromPlcMap(Broker.State);

  private void Step()
  {
    if (!IsPollingEnabled)
      return;

    Broker.ApplyWpfOutputs(WpfScratch);
    Broker.Poll();
    Broker.State.BitBytes.AsSpan(3, 3).CopyTo(WpfScratch.BitBytes.AsSpan(3, 3));
    Tick?.Invoke(this, EventArgs.Empty);
  }

  public void SetPollInterval(TimeSpan interval) => _timer.Interval = interval;

  /// <summary>When false, poll timer ticks are ignored (device “inactive”).</summary>
  public bool IsPollingEnabled { get; set; } = true;

  public void Dispose()
  {
    _timer.Stop();
  }
}
