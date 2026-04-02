namespace Vcd.Motion.SpiiPlus;

/// <summary>Default <see cref="IMotionCommands"/> over <see cref="IMotionGateway"/>.</summary>
public sealed class MotionCommands(IMotionGateway gateway) : IMotionCommands
{
  private readonly IMotionGateway _gateway = gateway ?? throw new ArgumentNullException(nameof(gateway));

  public Task EnableAxisAsync(int axisIndex, CancellationToken cancellationToken = default) =>
      _gateway.PulseIndexedCommandAsync(axisIndex, MotionVariableNames.RdEnaCmd, cancellationToken);

  public Task DisableAxisAsync(int axisIndex, CancellationToken cancellationToken = default) =>
      _gateway.PulseIndexedCommandAsync(axisIndex, MotionVariableNames.RdDisableCmd, cancellationToken);

  public Task HaltAxisAsync(int axisIndex, CancellationToken cancellationToken = default) =>
      _gateway.HaltAxisAsync(axisIndex, cancellationToken);

  public Task FaultClearAsync(int axisIndex, CancellationToken cancellationToken = default) =>
      _gateway.PulseIndexedCommandAsync(axisIndex, MotionVariableNames.RdFcleCmd, cancellationToken);

  public Task HomeAsync(int axisIndex, CancellationToken cancellationToken = default) =>
      _gateway.PulseIndexedCommandAsync(axisIndex, MotionVariableNames.RdHomeCmd, cancellationToken);

  public async Task MoveAbsoluteAsync(
      int axisIndex,
      double distance,
      AbsoluteMoveProfile profile,
      CancellationToken cancellationToken = default)
  {
    await _gateway
        .WriteIndexedGlobalRealAsync(
            axisIndex,
            MotionVariableNames.PcAcsDistance,
            distance,
            cancellationToken)
        .ConfigureAwait(false);
    await _gateway
        .WriteIndexedGlobalRealAsync(
            axisIndex,
            MotionVariableNames.PcAcsVelocity,
            profile.Velocity,
            cancellationToken)
        .ConfigureAwait(false);
    await _gateway
        .WriteIndexedGlobalRealAsync(
            axisIndex,
            MotionVariableNames.PcAcsAcc,
            profile.Acc,
            cancellationToken)
        .ConfigureAwait(false);
    await _gateway
        .WriteIndexedGlobalRealAsync(
            axisIndex,
            MotionVariableNames.PcAcsDec,
            profile.Dec,
            cancellationToken)
        .ConfigureAwait(false);
    await _gateway
        .WriteIndexedGlobalRealAsync(
            axisIndex,
            MotionVariableNames.PcAcsJerk,
            profile.Jerk,
            cancellationToken)
        .ConfigureAwait(false);
    await _gateway
        .PulseIndexedCommandAsync(axisIndex, MotionVariableNames.RdAbsCmd, cancellationToken)
        .ConfigureAwait(false);
  }

  public async Task MoveIncrementalAsync(
      int axisIndex,
      double distance,
      double velocity,
      CancellationToken cancellationToken = default)
  {
    await _gateway
        .WriteIndexedGlobalRealAsync(
            axisIndex,
            MotionVariableNames.PcAcsDistance,
            distance,
            cancellationToken)
        .ConfigureAwait(false);
    await _gateway
        .WriteIndexedGlobalRealAsync(
            axisIndex,
            MotionVariableNames.PcAcsVelocity,
            velocity,
            cancellationToken)
        .ConfigureAwait(false);
    await _gateway
        .PulseIndexedCommandAsync(axisIndex, MotionVariableNames.RdIncCmd, cancellationToken)
        .ConfigureAwait(false);
  }

  public async Task JogPressAsync(
      int axisIndex,
      double velocity,
      JogDirection direction,
      CancellationToken cancellationToken = default)
  {
    double v = direction == JogDirection.Plus ? Math.Abs(velocity) : -Math.Abs(velocity);
    await _gateway
        .WriteIndexedGlobalRealAsync(
            axisIndex,
            MotionVariableNames.PcAcsVelocity,
            v,
            cancellationToken)
        .ConfigureAwait(false);
    string cmd = direction == JogDirection.Plus
        ? MotionVariableNames.RdPJogCmd
        : MotionVariableNames.RdNJogCmd;
    await _gateway.WriteIndexedGlobalIntAsync(axisIndex, cmd, 1, cancellationToken).ConfigureAwait(false);
  }

  public Task JogReleaseAsync(
      int axisIndex,
      JogDirection direction,
      CancellationToken cancellationToken = default)
  {
    string cmd = direction == JogDirection.Plus
        ? MotionVariableNames.RdPJogCmd
        : MotionVariableNames.RdNJogCmd;
    return _gateway.WriteIndexedGlobalIntAsync(axisIndex, cmd, 0, cancellationToken);
  }

  public async Task StopAxisAsync(int axisIndex, CancellationToken cancellationToken = default)
  {
    await JogReleaseAsync(axisIndex, JogDirection.Plus, cancellationToken).ConfigureAwait(false);
    await JogReleaseAsync(axisIndex, JogDirection.Minus, cancellationToken).ConfigureAwait(false);
    await HaltAxisAsync(axisIndex, cancellationToken).ConfigureAwait(false);
  }
}
