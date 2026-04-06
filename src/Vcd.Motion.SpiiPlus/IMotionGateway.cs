namespace Vcd.Motion.SpiiPlus;

/// <summary>
/// SPiiPlus / ACS motion surface. All calls are serialized on a single worker
/// (SPEC_Motion_SpiiPlus §5).
/// </summary>
public interface IMotionGateway : IAsyncDisposable
{
  bool IsConnected { get; }

  /// <summary>Buffer 9 monitoring loop active (ON_MONITORING_FLAG).</summary>
  bool MonitoringActive { get; }

  /// <summary>Opens ACS communication if not already connected; otherwise no-op (no second OpenComm).</summary>
  Task ConnectAsync(CancellationToken cancellationToken = default);

  Task DisconnectAsync(CancellationToken cancellationToken = default);

  /// <summary>Enable or disable buffer 9 monitoring loop.</summary>
  Task SetMonitoringAsync(
      bool enabled,
      CancellationToken cancellationToken = default);

  /// <summary>
  /// Writes a REAL global array element at <paramref name="axisBufferIndex"/> (SPEC: PC_ACS_*(i)).
  /// Uses the same ProgramBuffer / index pattern as the ACS equipment program.
  /// </summary>
  Task WriteIndexedGlobalRealAsync(
      int axisBufferIndex,
      string variableName,
      double value,
      CancellationToken cancellationToken = default);

  /// <summary>
  /// Writes an INT global array element at <paramref name="axisBufferIndex"/> (SPEC: RD_*_CMD(i)).
  /// Use for jog level 0/1 and other level-style commands when the buffer expects it.
  /// </summary>
  Task WriteIndexedGlobalIntAsync(
      int axisBufferIndex,
      string variableName,
      int value,
      CancellationToken cancellationToken = default);

  /// <summary>
  /// Writes command 1 at the indexed RD slot (buffer clears it when consumed).
  /// <see cref="MotionVariableNames.RdHaltCmd"/> maps to <see cref="HaltAxisAsync"/> (MMI Halt), not a variable pulse.
  /// </summary>
  Task PulseIndexedCommandAsync(
      int axisBufferIndex,
      string commandVariableName,
      CancellationToken cancellationToken = default);

  /// <summary>MMI <c>Halt</c> for the axis (immediate stop).</summary>
  Task HaltAxisAsync(int axisIndex, CancellationToken cancellationToken = default);

  /// <summary>Same as <see cref="PulseIndexedCommandAsync"/>(0, …) for legacy callers.</summary>
  Task PulseCommandAsync(
      string commandVariableName,
      CancellationToken cancellationToken = default);

  Task<double> ReadAxisPositionAsync(
      int axisIndex,
      CancellationToken cancellationToken = default);

  Task<bool> ReadAxisAtHomeAsync(
      int axisIndex,
      CancellationToken cancellationToken = default);

  /// <summary>Live axis flags for HMI (stub simulates jog/moving; SPiiPlus uses controller motor state).</summary>
  Task<AxisMonitorState> ReadAxisMonitorStateAsync(
      int axisIndex,
      CancellationToken cancellationToken = default);

  /// <summary>Poll until axis reports home or timeout (default job timeout).</summary>
  Task WaitUntilAxisHomeAsync(
      int axisIndex,
      CancellationToken cancellationToken = default);

  /// <summary>
  /// Buffer jog: writes <see cref="MotionVariableNames.PcAcsVelocity"/> then sets
  /// <c>RD_pJog_CMD</c> or <c>RD_nJog_CMD</c> to 1 (not MMI <c>Jog</c> API).
  /// </summary>
  Task StartJogAsync(
      int axisBufferIndex,
      bool positive,
      double velocity,
      CancellationToken cancellationToken = default);

  /// <summary>Clears ±jog CMD bits for the axis (does not call <see cref="HaltAxisAsync"/>).</summary>
  Task StopJogAsync(
      int axisBufferIndex,
      CancellationToken cancellationToken = default);
}
