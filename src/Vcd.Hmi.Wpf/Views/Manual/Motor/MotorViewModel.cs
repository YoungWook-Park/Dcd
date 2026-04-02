using CommunityToolkit.Mvvm.ComponentModel;

namespace Vcd.Hmi.Wpf.Views.Manual.Motor;

public class MotorViewModel : ObservableObject
{
  #region Variable

  private string _hint = "Motor manual: servo, jog, inc/abs (stub).";

  #endregion

  public string Hint
  {
    get { return _hint; }
    set { SetProperty(ref _hint, value); }
  }
}
