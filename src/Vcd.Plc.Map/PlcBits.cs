namespace Vcd.Plc.Map;

/// <summary>Flat bit indices: B0 = 0..7, B1 = 8..15, B2 = 16..23, etc.</summary>
public static class PlcBits
{
  public const int DI_EStop_OK = 0;
  public const int DI_DoorClosed = 1;
  public const int DI_AirSupplyOK = 2;
  public const int DI_VacPumpRunning = 3;
  public const int DI_LowStageVacSensor = 4;
  public const int DI_HighStageVacSensor = 5;
  public const int DI_RobotGripVacSensor = 6;
  public const int DI_UpperChamberVacSensor = 7;

  public const int DI_ESC_ActiveFb = 8;
  public const int DI_UVW_HomeOK = 9;
  public const int DI_LowerChamberAtReady = 10;
  public const int DI_UpperChamberAtReady = 11;
  public const int DI_LowerChamberAtBond = 12;
  public const int DI_UpperChamberAtBond = 13;
  public const int DI_Material_LowStage = 14;
  public const int DI_Material_HighStage = 15;

  public const int DI_AtAtmospheric = 16;
  public const int DI_VentValveOpenFb = 17;

  public const int DO_VacPumpRequest = 24;
  public const int DO_LowStageVacOn = 25;
  public const int DO_HighStageVacOn = 26;
  public const int DO_RobotGripVacOn = 27;
  public const int DO_UpperChamberVacOn = 28;
  public const int DO_ESC_Enable = 29;
  public const int DO_RobotProgramStart = 30;
  public const int DO_SequenceReset = 31;

  public const int DO_ChamberMoveToBond = 34;
  public const int DO_ChamberMoveToReady = 35;

  public const int DO_VentValveOpen = 42;

  public const int B6_Cmd_Start = 48;
  public const int B6_Cmd_Stop = 49;
  public const int B6_Sts_SeqRunning = 50;
  public const int B6_Sts_SeqComplete = 51;
  public const int B6_Sts_SeqFault = 52;
  public const int B6_Sts_SeqHeld = 53;
  public const int B6_Alm_Any = 54;
  public const int B6_Ack_FaultClear = 55;
}
