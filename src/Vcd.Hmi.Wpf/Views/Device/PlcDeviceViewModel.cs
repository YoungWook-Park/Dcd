using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vcd.Contracts.Configuration;
using Vcd.Hmi.Wpf.Services;

namespace Vcd.Hmi.Wpf.Views.Device;

public partial class PlcDeviceViewModel : ObservableObject
{
  #region Variable

  private readonly IDialogService _dialogs;
  private readonly PlcEndpointOptions _plc;
  private readonly HmiPlcService _plcRuntime;
  private readonly HistorySamplingService? _historySampler;
  private readonly bool _historyEnabled;
  private readonly int _historySamplingIntervalMs;
  private readonly string _historyFileHint;
  private readonly string? _historyMongoConnectionString;
  private readonly string _historyStatusText;

  private string _plcHost = "";
  private int _plcPort;
  private int _pollIntervalMs;
  private int _plcConnectTimeoutMs;
  private bool _useSimulator;

  #endregion

  public PlcDeviceViewModel()
  {
    _dialogs = App.Dialogs;
    _plc = App.Plc;
    _plcRuntime = App.PlcRuntime;
    _historySampler = App.HistorySampler;
    _historyEnabled = App.History.Enabled;
    _historySamplingIntervalMs = App.History.SamplingIntervalMs;
    _historyFileHint = App.HistoryFileHint;
    _historyMongoConnectionString = App.History.MongoConnectionString;
    _historyStatusText = BuildHistoryStatusText();

    InitFromAppSettings();
  }

  private void InitFromAppSettings()
  {
    PlcHost = _plc.Host;
    PlcPort = _plc.Port;
    PollIntervalMs = _plc.PollIntervalMs;
    PlcConnectTimeoutMs = _plc.ConnectTimeoutMs;
    UseSimulator = _plc.UseSimulator;
    IsPlcDeviceActive = _plcRuntime.IsPollingEnabled;
  }

  private string BuildHistoryStatusText()
  {
    if (!_historyEnabled)
      return "History:Enabled=false in appsettings.";
    string mongo = string.IsNullOrWhiteSpace(_historyMongoConnectionString)
        ? string.Empty
        : " (+ MongoDB)";
    return $"Sampling timer {_historySamplingIntervalMs} ms. JSONL: {_historyFileHint}{mongo}";
  }

  public string HistoryStatusText => _historyStatusText;

  public bool CanToggleHistoryRecording =>
      _historyEnabled && _historySampler is not null;

  public bool HistoryRecording
  {
    get { return _historySampler?.IsRecording ?? false; }
    set
    {
      if (_historySampler is null)
        return;
      _historySampler.IsRecording = value;
      OnPropertyChanged();
    }
  }

  public bool IsPlcDeviceActive
  {
    get { return _plcRuntime.IsPollingEnabled; }
    set
    {
      if (_plcRuntime.IsPollingEnabled == value)
        return;
      _plcRuntime.IsPollingEnabled = value;
      OnPropertyChanged();
    }
  }

  public string PlcHost
  {
    get { return _plcHost; }
    set { SetProperty(ref _plcHost, value); }
  }

  public int PlcPort
  {
    get { return _plcPort; }
    set { SetProperty(ref _plcPort, value); }
  }

  public int PollIntervalMs
  {
    get { return _pollIntervalMs; }
    set { SetProperty(ref _pollIntervalMs, value); }
  }

  public int PlcConnectTimeoutMs
  {
    get { return _plcConnectTimeoutMs; }
    set { SetProperty(ref _plcConnectTimeoutMs, value); }
  }

  public bool UseSimulator
  {
    get { return _useSimulator; }
    set { SetProperty(ref _useSimulator, value); }
  }

  [RelayCommand]
  private void Apply()
  {
    _plc.Host = PlcHost;
    _plc.Port = PlcPort;
    _plc.PollIntervalMs = PollIntervalMs;
    _plc.ConnectTimeoutMs = PlcConnectTimeoutMs;
    _plc.UseSimulator = UseSimulator;
    _plcRuntime.SetPollInterval(TimeSpan.FromMilliseconds(PollIntervalMs));
    _dialogs.ShowInformation("PLC", "Settings applied for this session.");
  }
}
