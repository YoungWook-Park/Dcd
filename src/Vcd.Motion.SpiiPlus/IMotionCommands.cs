namespace Vcd.Motion.SpiiPlus;

/// <summary>
/// Domain-facing motion API for HMI, sequences, and upper layers. Implements the ACS buffer
/// contract (SPEC_Motion_SpiiPlus §3); uses <see cref="IMotionGateway"/> for transport.
/// </summary>
public interface IMotionCommands
{
  Task EnableAxisAsync(int axisIndex, CancellationToken cancellationToken = default);

  Task DisableAxisAsync(int axisIndex, CancellationToken cancellationToken = default);

  /// <summary>MMI <c>Halt</c> on the axis (immediate stop; use when RD commands are insufficient).</summary>
  Task HaltAxisAsync(int axisIndex, CancellationToken cancellationToken = default);

  Task FaultClearAsync(int axisIndex, CancellationToken cancellationToken = default);

  /// <summary>Pulse <see cref="MotionVariableNames.RdHomeCmd"/>; buffer runs homing (e.g. START axis,1).</summary>
  Task HomeAsync(int axisIndex, CancellationToken cancellationToken = default);

  /// <summary>Writes distance + profile globals, then pulses <see cref="MotionVariableNames.RdAbsCmd"/>.</summary>
  Task MoveAbsoluteAsync(
      int axisIndex,
      double distance,
      AbsoluteMoveProfile profile,
      CancellationToken cancellationToken = default);

  /// <summary>Writes distance + velocity globals, then pulses <see cref="MotionVariableNames.RdIncCmd"/>.</summary>
  Task MoveIncrementalAsync(
      int axisIndex,
      double distance,
      double velocity,
      CancellationToken cancellationToken = default);

  /// <summary>Hold-to-jog: set velocity then <c>RD_pJog_CMD</c> or <c>RD_nJog_CMD</c> to 1.</summary>
  Task JogPressAsync(
      int axisIndex,
      double velocity,
      JogDirection direction,
      CancellationToken cancellationToken = default);

  /// <summary>Release jog: clear the jog command bit for <paramref name="direction"/> to 0.</summary>
  Task JogReleaseAsync(
      int axisIndex,
      JogDirection direction,
      CancellationToken cancellationToken = default);

  /// <summary>Clears both jog bits and calls <see cref="HaltAxisAsync"/> (Stop / e-stop UI).</summary>
  Task StopAxisAsync(int axisIndex, CancellationToken cancellationToken = default);
}
