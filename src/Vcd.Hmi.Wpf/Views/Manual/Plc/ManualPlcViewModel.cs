using CommunityToolkit.Mvvm.ComponentModel;
using Vcd.Equipment.Core;
using Vcd.Hmi.Wpf.Services;
using Vcd.Plc.Map;

namespace Vcd.Hmi.Wpf.Views.Manual.Plc;

public partial class ManualPlcViewModel : ObservableObject
{
  #region Variable

  private readonly HmiPlcService _plc;
  private bool _syncFromPlc;

  #endregion

  public ManualPlcViewModel(HmiPlcService plc)
  {
    _plc = plc;
    _plc.Tick += (_, _) => RefreshDi();
    RefreshDi();
  }

  #region Bindable properties

  [ObservableProperty]
  private bool _doVacPumpRequest;

  [ObservableProperty]
  private bool _doLowStageVac;

  [ObservableProperty]
  private bool _doHighStageVac;

  [ObservableProperty]
  private bool _doVent;

  [ObservableProperty]
  private bool _doChamberBond;

  [ObservableProperty]
  private bool _doChamberReady;

  [ObservableProperty]
  private bool _diEStop;

  [ObservableProperty]
  private bool _diDoor;

  [ObservableProperty]
  private bool _diPumpRunning;

  [ObservableProperty]
  private bool _diLowVac;

  [ObservableProperty]
  private bool _diHighVac;

  [ObservableProperty]
  private bool _diAtAtmospheric;

  [ObservableProperty]
  private string _chamberKpa = "—";

  [ObservableProperty]
  private string _regulatorKpa = "—";

  [ObservableProperty]
  private string _escV = "—";

  [ObservableProperty]
  private bool _lowStageVacOk;

  [ObservableProperty]
  private bool _lowStageVacFault;

  [ObservableProperty]
  private bool _highStageVacOk;

  [ObservableProperty]
  private bool _highStageVacFault;

  #endregion

  #region PLC sync

  partial void OnDoVacPumpRequestChanged(bool value)
  {
    if (!_syncFromPlc)
      SetDo(PlcBits.DO_VacPumpRequest, value);
  }

  partial void OnDoLowStageVacChanged(bool value)
  {
    if (!_syncFromPlc)
      SetDo(PlcBits.DO_LowStageVacOn, value);
  }

  partial void OnDoHighStageVacChanged(bool value)
  {
    if (!_syncFromPlc)
      SetDo(PlcBits.DO_HighStageVacOn, value);
  }

  partial void OnDoVentChanged(bool value)
  {
    if (!_syncFromPlc)
      SetDo(PlcBits.DO_VentValveOpen, value);
  }

  partial void OnDoChamberBondChanged(bool value)
  {
    if (!_syncFromPlc)
      SetDo(PlcBits.DO_ChamberMoveToBond, value);
  }

  partial void OnDoChamberReadyChanged(bool value)
  {
    if (!_syncFromPlc)
      SetDo(PlcBits.DO_ChamberMoveToReady, value);
  }

  private void SetDo(int bit, bool value) =>
      PlcMapStateHelpers.SetBit(_plc.WpfScratch.BitBytes, bit, value);

  private void RefreshDi()
  {
    EquipmentSnapshot s = _plc.Snapshot;
    DiEStop = s.EStopOk;
    DiDoor = s.DoorClosed;
    DiPumpRunning = s.VacPumpRunning;
    DiLowVac = s.LowStageVacSensor;
    DiHighVac = s.HighStageVacSensor;
    DiAtAtmospheric = s.AtAtmospheric;
    ChamberKpa = (s.ChamberPressure_kPa_x100 / 100.0).ToString("0.0");
    RegulatorKpa = "—";
    EscV = "—";

    _syncFromPlc = true;
    try
    {
      DoVacPumpRequest = PlcMapStateHelpers.GetBit(
          _plc.WpfScratch.BitBytes, PlcBits.DO_VacPumpRequest);
      DoLowStageVac = PlcMapStateHelpers.GetBit(
          _plc.WpfScratch.BitBytes, PlcBits.DO_LowStageVacOn);
      DoHighStageVac = PlcMapStateHelpers.GetBit(
          _plc.WpfScratch.BitBytes, PlcBits.DO_HighStageVacOn);
      DoVent = PlcMapStateHelpers.GetBit(
          _plc.WpfScratch.BitBytes, PlcBits.DO_VentValveOpen);
      DoChamberBond = PlcMapStateHelpers.GetBit(
          _plc.WpfScratch.BitBytes, PlcBits.DO_ChamberMoveToBond);
      DoChamberReady = PlcMapStateHelpers.GetBit(
          _plc.WpfScratch.BitBytes, PlcBits.DO_ChamberMoveToReady);
    }
    finally
    {
      _syncFromPlc = false;
    }

    LowStageVacOk = DoLowStageVac && DiLowVac;
    LowStageVacFault = DoLowStageVac && !DiLowVac;
    HighStageVacOk = DoHighStageVac && DiHighVac;
    HighStageVacFault = DoHighStageVac && !DiHighVac;
  }

  #endregion
}
