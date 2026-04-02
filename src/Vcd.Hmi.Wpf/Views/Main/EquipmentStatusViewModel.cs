using CommunityToolkit.Mvvm.ComponentModel;

namespace Vcd.Hmi.Wpf.Views.Main;

/// <summary>Placeholder for chamber / equipment status animation (Phase 7).</summary>
public class EquipmentStatusViewModel : ObservableObject
{
  #region Variable

  private string _headline = "Equipment status";

  private string _detail = "Animation and live state will bind here (PLC snapshot / interlocks).";

  #endregion

  #region Bindable properties

  public string Headline
  {
    get { return _headline; }
    set { SetProperty(ref _headline, value); }
  }

  public string Detail
  {
    get { return _detail; }
    set { SetProperty(ref _detail, value); }
  }

  #endregion
}
