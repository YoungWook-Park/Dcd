using CommunityToolkit.Mvvm.ComponentModel;

namespace Vcd.Hmi.Wpf.Views.Device;

public partial class RobotDeviceViewModel : ObservableObject
{
  private bool _isRobotDeviceActive;

  public bool IsRobotDeviceActive
  {
    get { return _isRobotDeviceActive; }
    set { SetProperty(ref _isRobotDeviceActive, value); }
  }
}
