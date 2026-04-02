using Vcd.Plc.Map;

namespace Vcd.Equipment.Core;

/// <summary>Builds <see cref="EquipmentSnapshot"/> from <see cref="PlcMapState"/>.</summary>
public static class EquipmentSnapshotFactory
{
  /// <param name="upperChamberZ_mm">From motion / sim when available.</param>
  /// <param name="lowerChamberZ_mm">From motion / sim when available.</param>
  public static EquipmentSnapshot FromPlcMap(
      PlcMapState state,
      double? upperChamberZ_mm = null,
      double? lowerChamberZ_mm = null)
  {
    ReadOnlySpan<byte> b = state.BitBytes;
    return new EquipmentSnapshot(
        PlcMapStateHelpers.GetBit(b, PlcBits.DI_EStop_OK),
        PlcMapStateHelpers.GetBit(b, PlcBits.DI_DoorClosed),
        PlcMapStateHelpers.GetBit(b, PlcBits.DI_AirSupplyOK),
        PlcMapStateHelpers.GetBit(b, PlcBits.DI_VacPumpRunning),
        PlcMapStateHelpers.GetBit(b, PlcBits.DI_LowStageVacSensor),
        PlcMapStateHelpers.GetBit(b, PlcBits.DI_HighStageVacSensor),
        PlcMapStateHelpers.GetBit(b, PlcBits.DI_LowerChamberAtBond),
        PlcMapStateHelpers.GetBit(b, PlcBits.DI_UpperChamberAtBond),
        PlcMapStateHelpers.GetBit(b, PlcBits.DI_LowerChamberAtReady),
        PlcMapStateHelpers.GetBit(b, PlcBits.DI_UpperChamberAtReady),
        PlcMapStateHelpers.GetBit(b, PlcBits.DI_AtAtmospheric),
        PlcMapStateHelpers.GetBit(b, PlcBits.DO_VentValveOpen),
        state.Words[PlcWords.AI_ChamberPressure_kPa_x100],
        upperChamberZ_mm,
        lowerChamberZ_mm);
  }
}
