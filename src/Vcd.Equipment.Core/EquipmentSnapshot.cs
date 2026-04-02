namespace Vcd.Equipment.Core;

/// <summary>
/// Read-only view of equipment state from the PLC map (SPEC_Interlocks).
/// </summary>
public readonly record struct EquipmentSnapshot(
  bool EStopOk,
  bool DoorClosed,
  bool AirSupplyOk,
  bool VacPumpRunning,
  bool LowStageVacSensor,
  bool HighStageVacSensor,
  bool LowerAtBond,
  bool UpperAtBond,
  bool LowerAtReady,
  bool UpperAtReady,
  bool AtAtmospheric,
  bool VentValveOpen,
  ushort ChamberPressure_kPa_x100,
  double? UpperChamberZ_mm,
  double? LowerChamberZ_mm);
