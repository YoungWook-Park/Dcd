using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vcd.Contracts.Define;
using Vcd.Hmi.Wpf.Services;
using Vcd.Hmi.Wpf.Views.Device;
using Vcd.Hmi.Wpf.Views.Manual;
using Vcd.Hmi.Wpf.Views.Monitor;
using Vcd.Hmi.Wpf.Views.Recipe;
using Vcd.Hmi.Wpf.Views.Teach;

namespace Vcd.Hmi.Wpf;

public partial class MainWindowViewModel : ObservableObject
{
  #region Variable

  private readonly IDialogService _dialogs;

  private object? _currentPanel;
  private bool _isSequenceRunning;

  #endregion

  public MainWindowViewModel()
  {
    _dialogs = App.Dialogs;
    InitChildViewModels();
    InitShellState();
  }

  #region Construction / initialization

  private void InitChildViewModels()
  {
    Device = new DeviceShellViewModel();
    Recipe = new RecipeViewModel();
    Teach = new TeachViewModel();
    Manual = new ManualViewModel();
    Monitor = new Monitor3DViewModel();
  }

  private void InitShellState()
  {
    CurrentPanel = Device;
  }

  #endregion

  public DeviceShellViewModel Device { get; private set; } = null!;

  public RecipeViewModel Recipe { get; private set; } = null!;

  public TeachViewModel Teach { get; private set; } = null!;

  public ManualViewModel Manual { get; private set; } = null!;

  public Monitor3DViewModel Monitor { get; private set; } = null!;

  #region Bindable properties

  public object? CurrentPanel
  {
    get { return _currentPanel; }
    set { SetProperty(ref _currentPanel, value); }
  }

  public bool IsSequenceRunning
  {
    get { return _isSequenceRunning; }
    set
    {
      if (!SetProperty(ref _isSequenceRunning, value))
        return;
      OnPropertyChanged(nameof(CanStartSequence));
      OnPropertyChanged(nameof(CanStopSequence));
    }
  }

  public bool CanStartSequence
  {
    get { return !IsSequenceRunning; }
  }

  public bool CanStopSequence
  {
    get { return IsSequenceRunning; }
  }

  #endregion

  #region Navigation commands

  [RelayCommand]
  private void NavigateDevice()
  {
    CurrentPanel = Device;
  }

  [RelayCommand]
  private void NavigateRecipe()
  {
    CurrentPanel = Recipe;
  }

  [RelayCommand]
  private void NavigateTeach()
  {
    CurrentPanel = Teach;
  }

  [RelayCommand]
  private void NavigateManual()
  {
    CurrentPanel = Manual;
  }

  [RelayCommand]
  private void NavigateMonitor()
  {
    CurrentPanel = Monitor;
  }

  #endregion

  #region Sequence commands

  [RelayCommand]
  private async Task StartAutoAsync()
  {
    IsSequenceRunning = true;
    try
    {
      var r = await App.Sequence.StartAsync(SequenceDef.AutoMain).ConfigureAwait(true);
      if (!r.IsSuccess)
      {
        _dialogs.ShowError(
            "Sequence",
            $"{r.FailedStepId}: {r.ErrorMessage}");
      }
    }
    catch (OperationCanceledException)
    {
    }
    catch (Exception ex)
    {
      _dialogs.ShowError("Sequence", ex.Message);
    }
    finally
    {
      IsSequenceRunning = false;
    }
  }

  [RelayCommand]
  private void StopAuto()
  {
    App.Sequence.RequestStop();
  }

  #endregion
}
