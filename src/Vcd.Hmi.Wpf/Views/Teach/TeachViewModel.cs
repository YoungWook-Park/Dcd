using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vcd.Contracts.Define;
using Vcd.Hmi.Wpf.Services;
using Vcd.Motion.SpiiPlus;

namespace Vcd.Hmi.Wpf.Views.Teach;

public partial class TeachViewModel : ObservableObject
{
  private readonly IDialogService _dialogs;
  private readonly IMotionCommands _motion;

  private double _jogVelocity = 10;
  private double _incMoveDistance = 10;
  private MotionAxisDescriptor _selectedJogAxis;

  public TeachViewModel()
  {
    _dialogs = App.Dialogs;
    _motion = App.MotionCommands;
    _selectedJogAxis = EqpDefine.MotionAxes[0];
    foreach (MotionAxisDescriptor d in EqpDefine.MotionAxes)
      JogAxisOptions.Add(d);

    foreach (MotionAxisDescriptor d in EqpDefine.MotionAxes)
      Axes.Add(new AxisStatusRow(d.MotionName));
  }

  public ObservableCollection<AxisStatusRow> Axes { get; } = new();

  public ObservableCollection<MotionAxisDescriptor> JogAxisOptions { get; } = new();

  public double JogVelocity
  {
    get { return _jogVelocity; }
    set { SetProperty(ref _jogVelocity, value); }
  }

  /// <summary>Stub/inc move step distance (PC_ACS_DISTANCE).</summary>
  public double IncMoveDistance
  {
    get { return _incMoveDistance; }
    set { SetProperty(ref _incMoveDistance, value); }
  }

  public MotionAxisDescriptor SelectedJogAxis
  {
    get { return _selectedJogAxis; }
    set
    {
      if (!SetProperty(ref _selectedJogAxis, value))
        return;
      OnPropertyChanged(nameof(JogAxisBufferIndex));
    }
  }

  /// <summary>Same as <see cref="MotionAxisDescriptor.AxisBufferIndex"/> of <see cref="SelectedJogAxis"/>.</summary>
  public int JogAxisBufferIndex => SelectedJogAxis.AxisBufferIndex;

  private static async Task EnsureMotionConnectedAsync()
  {
    if (App.Motion.IsConnected)
      return;
    await App.Motion.ConnectAsync().ConfigureAwait(true);
  }

  [RelayCommand]
  private async Task JogPositivePressAsync()
  {
    try
    {
      await EnsureMotionConnectedAsync().ConfigureAwait(true);
      await _motion
          .JogPressAsync(JogAxisBufferIndex, JogVelocity, JogDirection.Plus)
          .ConfigureAwait(true);
    }
    catch (Exception ex)
    {
      _dialogs.ShowError("Teach", ex.Message);
    }
  }

  [RelayCommand]
  private async Task JogPositiveReleaseAsync()
  {
    try
    {
      await _motion.JogReleaseAsync(JogAxisBufferIndex, JogDirection.Plus).ConfigureAwait(true);
    }
    catch (Exception ex)
    {
      _dialogs.ShowError("Teach", ex.Message);
    }
  }

  [RelayCommand]
  private async Task JogNegativePressAsync()
  {
    try
    {
      await EnsureMotionConnectedAsync().ConfigureAwait(true);
      await _motion
          .JogPressAsync(JogAxisBufferIndex, JogVelocity, JogDirection.Minus)
          .ConfigureAwait(true);
    }
    catch (Exception ex)
    {
      _dialogs.ShowError("Teach", ex.Message);
    }
  }

  [RelayCommand]
  private async Task JogNegativeReleaseAsync()
  {
    try
    {
      await _motion.JogReleaseAsync(JogAxisBufferIndex, JogDirection.Minus).ConfigureAwait(true);
    }
    catch (Exception ex)
    {
      _dialogs.ShowError("Teach", ex.Message);
    }
  }

  [RelayCommand]
  private async Task IncMoveAsync()
  {
    try
    {
      await EnsureMotionConnectedAsync().ConfigureAwait(true);
      await _motion
          .MoveIncrementalAsync(JogAxisBufferIndex, IncMoveDistance, JogVelocity)
          .ConfigureAwait(true);
    }
    catch (Exception ex)
    {
      _dialogs.ShowError("Teach", ex.Message);
    }
  }

  [RelayCommand]
  private async Task StopMotionAsync()
  {
    try
    {
      if (!App.Motion.IsConnected)
        return;
      await _motion.StopAxisAsync(JogAxisBufferIndex).ConfigureAwait(true);
    }
    catch (Exception ex)
    {
      _dialogs.ShowError("Teach", ex.Message);
    }
  }

  [RelayCommand]
  private void SaveRecipeStub() =>
      _dialogs.ShowInformation("Teach", "Recipe save/load: use Recipe tab / folder.");

  [RelayCommand]
  private void LoadRecipeStub() =>
      _dialogs.ShowInformation("Teach", "Recipe save/load: use Recipe tab / folder.");
}

public sealed class AxisStatusRow
{
  public AxisStatusRow(string name) => Name = name;

  public string Name { get; }

  public string ServoOn => "—";

  public string Home => "—";

  public string Moving => "—";

  public string Fault => "—";
}
