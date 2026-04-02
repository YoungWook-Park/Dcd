namespace Vcd.Motion.SpiiPlus;

/// <summary>ACS variable names from SPEC (pulse / monitor contract).</summary>
public static class MotionVariableNames
{
  public const string OnMonitoringFlag = "ON_MONITORING_FLAG";

  public const string RdEnaCmd = "RD_Ena_CMD";
  public const string RdDisableCmd = "RD_Disable_CMD";
  public const string RdHaltCmd = "RD_Halt_CMD";
  public const string RdFcleCmd = "RD_Fcle_CMD";
  public const string RdAbsCmd = "RD_Abs_CMD";
  public const string RdIncCmd = "RD_Inc_CMD";
  public const string RdPJogCmd = "RD_pJog_CMD";
  public const string RdNJogCmd = "RD_nJog_CMD";
  public const string RdHomeCmd = "RD_Home_CMD";

  /// <summary>Per-axis distance for abs/inc (ACS array).</summary>
  public const string PcAcsDistance = "PC_ACS_DISTANCE";

  /// <summary>Per-axis velocity (ACS array).</summary>
  public const string PcAcsVelocity = "PC_ACS_VELOCITY";

  public const string PcAcsAcc = "PC_ACS_ACC";
  public const string PcAcsDec = "PC_ACS_DEC";
  public const string PcAcsJerk = "PC_ACS_JERK";
}
