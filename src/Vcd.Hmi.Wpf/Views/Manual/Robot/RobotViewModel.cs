using CommunityToolkit.Mvvm.ComponentModel;

namespace Vcd.Hmi.Wpf.Views.Manual.Robot;

public class RobotViewModel : ObservableObject
{
  #region Variable

  private string _hint = "Robot manual: stop, teach positions (stub).";

  #endregion

  public string Hint
  {
    get { return _hint; }
    set { SetProperty(ref _hint, value); }
  }
}
