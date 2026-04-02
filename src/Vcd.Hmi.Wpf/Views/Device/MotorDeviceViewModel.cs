using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vcd.Contracts.Configuration;
using Vcd.Hmi.Wpf.Services;
using Vcd.Motion.SpiiPlus;

namespace Vcd.Hmi.Wpf.Views.Device;

public partial class MotorDeviceViewModel : ObservableObject
{
  private readonly IDialogService _dialogs;
  private readonly IMotionGateway _motion;
  private readonly MotionUiOptions _motionUi;

  private bool _isMotorDeviceActive;
  private int _motionConnectTimeoutMs;
  private int _motionJobTimeoutMs;

  public MotorDeviceViewModel()
  {
    _dialogs = App.Dialogs;
    _motion = App.Motion;
    _motionUi = App.MotionUi;
    MotionConnectTimeoutMs = _motionUi.ConnectTimeoutMs;
    MotionJobTimeoutMs = _motionUi.JobTimeoutMs;
    _isMotorDeviceActive = _motion.IsConnected;
  }

  public string MotionBackendText =>
      _motionUi.UseSpiiPlusSimulator ? "ACS SPiiPlus (OpenCommSimulator)" : "In-memory stub";

  public bool IsMotorDeviceActive
  {
    get { return _isMotorDeviceActive; }
    set
    {
      if (!SetProperty(ref _isMotorDeviceActive, value))
        return;
      _ = SetMotorActiveAsync(value);
    }
  }

  public string MotionConnectionText => _motion.IsConnected ? "Connected" : "Disconnected";

  public string MotionStateLine => $"State: {MotionConnectionText}";

  public int MotionConnectTimeoutMs
  {
    get { return _motionConnectTimeoutMs; }
    set { SetProperty(ref _motionConnectTimeoutMs, value); }
  }

  public int MotionJobTimeoutMs
  {
    get { return _motionJobTimeoutMs; }
    set { SetProperty(ref _motionJobTimeoutMs, value); }
  }

  private async Task SetMotorActiveAsync(bool on)
  {
    try
    {
      if (on)
        await _motion.ConnectAsync().ConfigureAwait(true);
      else
        await _motion.DisconnectAsync().ConfigureAwait(true);
    }
    catch (Exception ex)
    {
      _isMotorDeviceActive = !on;
      OnPropertyChanged(nameof(IsMotorDeviceActive));
      _dialogs.ShowError("Motor", ex.Message);
    }
    finally
    {
      OnPropertyChanged(nameof(MotionConnectionText));
      OnPropertyChanged(nameof(MotionStateLine));
    }
  }

  [RelayCommand]
  private void Apply()
  {
    _motionUi.ConnectTimeoutMs = MotionConnectTimeoutMs;
    _motionUi.JobTimeoutMs = MotionJobTimeoutMs;
    _dialogs.ShowInformation("Motor", "Timeouts updated for this session (gateway instances keep prior timeouts until reconnect).");
  }
}
