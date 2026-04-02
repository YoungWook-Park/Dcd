using ACS.SPiiPlusNET;

namespace Vcd.Motion.SpiiPlus;

/// <summary>
/// PC-owned shadow of ACS global arrays. Writes send the full vector from global memory
/// (<see cref="ProgramBuffer.ACSC_NONE"/>). Seeded from the controller once per connection at
/// Connect or Activate (whichever comes first) — SPEC §9.
/// </summary>
internal sealed class MotionPcGlobalMirror
{
  public MotionPcGlobalMirror(int length)
  {
    if (length <= 0 || length > 64)
      throw new ArgumentOutOfRangeException(nameof(length));

    Length = length;
    PcAcsDistance = new double[length];
    PcAcsVelocity = new double[length];
    PcAcsAcc = new double[length];
    PcAcsDec = new double[length];
    PcAcsJerk = new double[length];
    RdEnaCmd = new int[length];
    RdDisableCmd = new int[length];
    RdHaltCmd = new int[length];
    RdFcleCmd = new int[length];
    RdAbsCmd = new int[length];
    RdIncCmd = new int[length];
    RdPJogCmd = new int[length];
    RdNJogCmd = new int[length];
    RdHomeCmd = new int[length];
  }

  public int Length { get; }

  public double[] PcAcsDistance { get; }
  public double[] PcAcsVelocity { get; }
  public double[] PcAcsAcc { get; }
  public double[] PcAcsDec { get; }
  public double[] PcAcsJerk { get; }

  public int[] RdEnaCmd { get; }
  public int[] RdDisableCmd { get; }
  public int[] RdHaltCmd { get; }
  public int[] RdFcleCmd { get; }
  public int[] RdAbsCmd { get; }
  public int[] RdIncCmd { get; }
  public int[] RdPJogCmd { get; }
  public int[] RdNJogCmd { get; }
  public int[] RdHomeCmd { get; }

  /// <summary>Read all mirrored globals from ACS.</summary>
  public void SeedFromController(Api api)
  {
    SpiiPlusVariableAccess.TryReadGlobalRealVector(api, MotionVariableNames.PcAcsDistance, PcAcsDistance);
    SpiiPlusVariableAccess.TryReadGlobalRealVector(api, MotionVariableNames.PcAcsVelocity, PcAcsVelocity);
    SpiiPlusVariableAccess.TryReadGlobalRealVector(api, MotionVariableNames.PcAcsAcc, PcAcsAcc);
    SpiiPlusVariableAccess.TryReadGlobalRealVector(api, MotionVariableNames.PcAcsDec, PcAcsDec);
    SpiiPlusVariableAccess.TryReadGlobalRealVector(api, MotionVariableNames.PcAcsJerk, PcAcsJerk);

    SpiiPlusVariableAccess.TryReadGlobalIntVector(api, MotionVariableNames.RdEnaCmd, RdEnaCmd);
    SpiiPlusVariableAccess.TryReadGlobalIntVector(api, MotionVariableNames.RdDisableCmd, RdDisableCmd);
    SpiiPlusVariableAccess.TryReadGlobalIntVector(api, MotionVariableNames.RdHaltCmd, RdHaltCmd);
    SpiiPlusVariableAccess.TryReadGlobalIntVector(api, MotionVariableNames.RdFcleCmd, RdFcleCmd);
    SpiiPlusVariableAccess.TryReadGlobalIntVector(api, MotionVariableNames.RdAbsCmd, RdAbsCmd);
    SpiiPlusVariableAccess.TryReadGlobalIntVector(api, MotionVariableNames.RdIncCmd, RdIncCmd);
    SpiiPlusVariableAccess.TryReadGlobalIntVector(api, MotionVariableNames.RdPJogCmd, RdPJogCmd);
    SpiiPlusVariableAccess.TryReadGlobalIntVector(api, MotionVariableNames.RdNJogCmd, RdNJogCmd);
    SpiiPlusVariableAccess.TryReadGlobalIntVector(api, MotionVariableNames.RdHomeCmd, RdHomeCmd);
  }

  public void SetReal(int axisIndex, string variableName, double value)
  {
    ThrowIfAxis(axisIndex);
    ResolveReal(variableName)[axisIndex] = value;
  }

  public void FlushReal(Api api, string variableName) =>
      SpiiPlusVariableAccess.WriteGlobalRealVector(api, variableName, ResolveReal(variableName));

  public void SetInt(int axisIndex, string variableName, int value)
  {
    ThrowIfAxis(axisIndex);
    ResolveInt(variableName)[axisIndex] = value;
  }

  public void FlushInt(Api api, string variableName) =>
      SpiiPlusVariableAccess.WriteGlobalIntVector(api, variableName, ResolveInt(variableName));

  /// <summary>
  /// Writes 1 at index, flushes to ACS, then shadow cell 0 (buffer consumes pulse).
  /// </summary>
  public void PulseIntAndFlush(Api api, int axisIndex, string variableName)
  {
    ThrowIfAxis(axisIndex);
    int[] target = ResolveInt(variableName);
    target[axisIndex] = 1;
    SpiiPlusVariableAccess.WriteGlobalIntVector(api, variableName, target);
    target[axisIndex] = 0;
  }

  /// <summary>Stub: pulse-shaped shadow only (1 then 0), no bus write.</summary>
  public void PulseIntShadowOnly(int axisIndex, string variableName)
  {
    ThrowIfAxis(axisIndex);
    int[] target = ResolveInt(variableName);
    target[axisIndex] = 1;
    target[axisIndex] = 0;
  }

  private double[] ResolveReal(string variableName)
  {
    if (string.Equals(variableName, MotionVariableNames.PcAcsDistance, StringComparison.Ordinal))
      return PcAcsDistance;
    if (string.Equals(variableName, MotionVariableNames.PcAcsVelocity, StringComparison.Ordinal))
      return PcAcsVelocity;
    if (string.Equals(variableName, MotionVariableNames.PcAcsAcc, StringComparison.Ordinal))
      return PcAcsAcc;
    if (string.Equals(variableName, MotionVariableNames.PcAcsDec, StringComparison.Ordinal))
      return PcAcsDec;
    if (string.Equals(variableName, MotionVariableNames.PcAcsJerk, StringComparison.Ordinal))
      return PcAcsJerk;
    throw new ArgumentException($"Unknown REAL global: {variableName}", nameof(variableName));
  }

  private int[] ResolveInt(string variableName)
  {
    if (string.Equals(variableName, MotionVariableNames.RdEnaCmd, StringComparison.OrdinalIgnoreCase))
      return RdEnaCmd;
    if (string.Equals(variableName, MotionVariableNames.RdDisableCmd, StringComparison.OrdinalIgnoreCase))
      return RdDisableCmd;
    if (string.Equals(variableName, MotionVariableNames.RdHaltCmd, StringComparison.OrdinalIgnoreCase))
      return RdHaltCmd;
    if (string.Equals(variableName, MotionVariableNames.RdFcleCmd, StringComparison.OrdinalIgnoreCase))
      return RdFcleCmd;
    if (string.Equals(variableName, MotionVariableNames.RdAbsCmd, StringComparison.OrdinalIgnoreCase))
      return RdAbsCmd;
    if (string.Equals(variableName, MotionVariableNames.RdIncCmd, StringComparison.OrdinalIgnoreCase))
      return RdIncCmd;
    if (string.Equals(variableName, MotionVariableNames.RdPJogCmd, StringComparison.OrdinalIgnoreCase))
      return RdPJogCmd;
    if (string.Equals(variableName, MotionVariableNames.RdNJogCmd, StringComparison.OrdinalIgnoreCase))
      return RdNJogCmd;
    if (string.Equals(variableName, MotionVariableNames.RdHomeCmd, StringComparison.OrdinalIgnoreCase))
      return RdHomeCmd;
    throw new ArgumentException($"Unknown INT global: {variableName}", nameof(variableName));
  }

  private void ThrowIfAxis(int axisIndex)
  {
    if ((uint)axisIndex >= (uint)Length)
      throw new ArgumentOutOfRangeException(nameof(axisIndex));
  }
}
