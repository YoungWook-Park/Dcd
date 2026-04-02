using System.Diagnostics;
using System.Windows.Threading;
using Vcd.Contracts.Configuration;
using Vcd.Equipment.Core;
using Vcd.Equipment.History;

namespace Vcd.Hmi.Wpf.Services;

/// <summary>2 s (configurable) sampling to <see cref="IHistorySink"/>.</summary>
public sealed class HistorySamplingService : IAsyncDisposable
{
  private readonly HmiPlcService _plc;
  private readonly IHistorySink _sink;
  private readonly HistoryOptions _options;
  private readonly DispatcherTimer _timer;

  public HistorySamplingService(
      HmiPlcService plc,
      IHistorySink sink,
      HistoryOptions options)
  {
    _plc = plc;
    _sink = sink;
    _options = options;
    int ms = Math.Clamp(options.SamplingIntervalMs, 250, 60_000);
    _timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(ms) };
    _timer.Tick += (_, _) => _ = OnTickAsync();
    if (options.Enabled)
      _timer.Start();
  }

  public bool IsRecording { get; set; }

  public int? ActiveRecipeId { get; set; }

  private async Task OnTickAsync()
  {
    if (!_options.Enabled || !IsRecording)
      return;

    EquipmentSnapshot s = _plc.Snapshot;
    var rec = new LaminationSampleRecord(
        DateTimeOffset.UtcNow,
        s.ChamberPressure_kPa_x100 / 100.0,
        s.VacPumpRunning,
        s.LowStageVacSensor,
        s.HighStageVacSensor,
        App.ActiveRecipeId);

    try
    {
      await _sink.WriteAsync(rec).ConfigureAwait(true);
    }
    catch (Exception ex)
    {
      Debug.WriteLine($"History sink: {ex.Message}");
    }
  }

  public async ValueTask DisposeAsync()
  {
    _timer.Stop();
    if (_sink is IAsyncDisposable ad)
      await ad.DisposeAsync().ConfigureAwait(false);
    else if (_sink is IDisposable d)
      d.Dispose();
  }
}
