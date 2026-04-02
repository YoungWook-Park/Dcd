using CommunityToolkit.Mvvm.ComponentModel;
using Vcd.Hmi.Wpf.Views.Main;

namespace Vcd.Hmi.Wpf.Views.Device;

public sealed class DeviceShellViewModel : ObservableObject
{
  public DeviceShellViewModel()
  {
    EquipmentStatus = new EquipmentStatusViewModel();
    Plc = new PlcDeviceViewModel();
    Motor = new MotorDeviceViewModel();
    Robot = new RobotDeviceViewModel();
  }

  public EquipmentStatusViewModel EquipmentStatus { get; }

  public PlcDeviceViewModel Plc { get; }

  public MotorDeviceViewModel Motor { get; }

  public RobotDeviceViewModel Robot { get; }
}
