namespace Vcd.Plc.Map;

/// <summary>
/// Updates PLC-owned DI bits and AI words from DO/AO (SPEC_Control_IO).
/// </summary>
public sealed class PlcSimulator
{
  /// <summary>kPa×100 at ~1 atm for 16-bit channel.</summary>
  public const ushort Atmosphere_kPa_x100 = 10133;

  public const ushort VacuumRough_kPa_x100 = 50;

  private const int PressureStep_kPa_x100 = 200;

  public void Step(PlcMapState s)
  {
    Span<byte> b = s.BitBytes;

    if (PlcMapStateHelpers.GetBit(b, PlcBits.DO_ChamberMoveToBond))
    {
      PlcMapStateHelpers.SetBit(b, PlcBits.DI_LowerChamberAtBond, true);
      PlcMapStateHelpers.SetBit(b, PlcBits.DI_UpperChamberAtBond, true);
      PlcMapStateHelpers.SetBit(b, PlcBits.DI_LowerChamberAtReady, false);
      PlcMapStateHelpers.SetBit(b, PlcBits.DI_UpperChamberAtReady, false);
    }

    if (PlcMapStateHelpers.GetBit(b, PlcBits.DO_ChamberMoveToReady))
    {
      PlcMapStateHelpers.SetBit(b, PlcBits.DI_LowerChamberAtBond, false);
      PlcMapStateHelpers.SetBit(b, PlcBits.DI_UpperChamberAtBond, false);
      PlcMapStateHelpers.SetBit(b, PlcBits.DI_LowerChamberAtReady, true);
      PlcMapStateHelpers.SetBit(b, PlcBits.DI_UpperChamberAtReady, true);
    }

    bool bondOk =
        PlcMapStateHelpers.GetBit(b, PlcBits.DI_LowerChamberAtBond) &&
        PlcMapStateHelpers.GetBit(b, PlcBits.DI_UpperChamberAtBond);

    bool pumpRequest =
        PlcMapStateHelpers.GetBit(b, PlcBits.DO_VacPumpRequest) &&
        PlcMapStateHelpers.GetBit(b, PlcBits.DI_EStop_OK) &&
        PlcMapStateHelpers.GetBit(b, PlcBits.DI_DoorClosed) &&
        bondOk;

    PlcMapStateHelpers.SetBit(b, PlcBits.DI_VacPumpRunning, pumpRequest);

    bool vent = PlcMapStateHelpers.GetBit(b, PlcBits.DO_VentValveOpen);
    PlcMapStateHelpers.SetBit(b, PlcBits.DI_VentValveOpenFb, vent);

    ref ushort chamber = ref s.Words[PlcWords.AI_ChamberPressure_kPa_x100];
    if (vent)
    {
      int next = Math.Min(chamber + PressureStep_kPa_x100, Atmosphere_kPa_x100);
      chamber = (ushort)next;
      if (chamber >= Atmosphere_kPa_x100 - PressureStep_kPa_x100)
        PlcMapStateHelpers.SetBit(b, PlcBits.DI_AtAtmospheric, true);
    }
    else if (pumpRequest &&
        PlcMapStateHelpers.GetBit(b, PlcBits.DO_LowStageVacOn) &&
        PlcMapStateHelpers.GetBit(b, PlcBits.DO_HighStageVacOn))
    {
      int next = Math.Max((int)chamber - PressureStep_kPa_x100, VacuumRough_kPa_x100);
      chamber = (ushort)next;
      PlcMapStateHelpers.SetBit(b, PlcBits.DI_AtAtmospheric, false);
      if (chamber <= VacuumRough_kPa_x100 + PressureStep_kPa_x100)
      {
        PlcMapStateHelpers.SetBit(b, PlcBits.DI_LowStageVacSensor, true);
        PlcMapStateHelpers.SetBit(b, PlcBits.DI_HighStageVacSensor, true);
      }
    }
    else
    {
      PlcMapStateHelpers.SetBit(b, PlcBits.DI_LowStageVacSensor, false);
      PlcMapStateHelpers.SetBit(b, PlcBits.DI_HighStageVacSensor, false);
    }
  }
}
