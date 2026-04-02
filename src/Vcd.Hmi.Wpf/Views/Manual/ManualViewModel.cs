using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Vcd.Hmi.Wpf.Views.Manual.Motor;
using Vcd.Hmi.Wpf.Views.Manual.Plc;
using Vcd.Hmi.Wpf.Views.Manual.Robot;

namespace Vcd.Hmi.Wpf.Views.Manual;

public partial class ManualViewModel : ObservableObject
{
  #region Variable

  private object? _currentManualSection;

  #endregion

  public ManualViewModel()
  {
    Plc = new ManualPlcViewModel(App.PlcRuntime);
    Motor = new MotorViewModel();
    Robot = new RobotViewModel();
    CurrentManualSection = Plc;
  }

  public ManualPlcViewModel Plc { get; }

  public MotorViewModel Motor { get; }

  public RobotViewModel Robot { get; }

  public object? CurrentManualSection
  {
    get { return _currentManualSection; }
    set { SetProperty(ref _currentManualSection, value); }
  }

  [RelayCommand]
  private void ShowPlc()
  {
    CurrentManualSection = Plc;
  }

  [RelayCommand]
  private void ShowMotor()
  {
    CurrentManualSection = Motor;
  }

  [RelayCommand]
  private void ShowRobot()
  {
    CurrentManualSection = Robot;
  }
}
