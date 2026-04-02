namespace Vcd.Plc.Map;

/// <summary>Word index i corresponds to Wi in SPEC (W0..W31).</summary>
public static class PlcWords
{
  public const int AI_ChamberPressure_kPa_x100 = 0;
  public const int AI_RegulatorPressure_kPa_x100 = 1;
  public const int AI_Loadcell_N_x10 = 2;
  public const int AI_ESC_Voltage_x100 = 3;
  public const int SeqCycleId = 4;
  public const int FaultCode = 5;
  public const int RobotPos_X_mm = 6;
  public const int RobotPos_Y_mm = 7;
  public const int RobotPos_Theta_mdeg = 8;

  public const int AO_ESC_VoltageSet_x100 = 20;
  public const int AO_RegulatorSetpoint_kPa_x100 = 21;
  public const int SeqStepId = 22;
}
