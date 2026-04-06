using ACS.SPiiPlusNET;

namespace Vcd.Motion.SpiiPlus;

/// <summary>
/// ACS SPiiPlus .NET gateway (simulator or future Ethernet). API calls run on <see cref="MotionJobQueue"/> worker.
/// Connection pattern follows MMI <c>Demo CS</c>: <see cref="Api.OpenCommSimulator"/>, <see cref="Api.CloseComm"/>.
/// </summary>
public sealed class SpiiPlusMotionGateway : IMotionGateway, IAsyncDisposable
{
  private readonly MotionOptions _options;
  private readonly MotionJobQueue _queue = new();
  private readonly Api _api = new();
  private readonly MotionPcGlobalMirror _mirror;
  private volatile bool _connected;
  private volatile bool _monitoring;
  private bool _mirrorSeeded;

  public SpiiPlusMotionGateway(MotionOptions? options = null)
  {
    _options = options ?? new MotionOptions();
    _mirror = new MotionPcGlobalMirror(_options.GlobalArrayLength);
  }

  public bool IsConnected => _connected;

  public bool MonitoringActive => _monitoring;

  public Task ConnectAsync(CancellationToken cancellationToken = default)
  {
    if (_connected)
      return Task.CompletedTask;

    return _queue.EnqueueAsync(
        _ =>
        {
          if (_connected)
            return Task.CompletedTask;

          _api.OpenCommSimulator();
          _connected = true;
          TrySeedMirrorFromController();
          return Task.CompletedTask;
        },
        cancellationToken,
        _options.ConnectTimeout);
  }

  public Task DisconnectAsync(CancellationToken cancellationToken = default) =>
      _queue.EnqueueAsync(
          _ =>
          {
            try
            {
              _api.CloseComm();
            }
            finally
            {
              _monitoring = false;
              _connected = false;
              _mirrorSeeded = false;
            }

            return Task.CompletedTask;
          },
          cancellationToken,
          _options.DefaultJobTimeout);

  public Task SetMonitoringAsync(
      bool enabled,
      CancellationToken cancellationToken = default) =>
      _queue.EnqueueAsync(
          _ =>
          {
            if (!_connected)
              throw new InvalidOperationException("Not connected.");

            _api.WriteVariable(
                enabled ? 1 : 0,
                MotionVariableNames.OnMonitoringFlag,
                ProgramBuffer.ACSC_NONE,
                -1,
                -1,
                -1,
                -1);
            _monitoring = enabled;
            if (enabled)
              TrySeedMirrorFromController();
            return Task.CompletedTask;
          },
          cancellationToken,
          _options.DefaultJobTimeout);

  public Task WriteIndexedGlobalRealAsync(
      int axisBufferIndex,
      string variableName,
      double value,
      CancellationToken cancellationToken = default) =>
      _queue.EnqueueAsync(
          _ =>
          {
            if (!_connected)
              throw new InvalidOperationException("Not connected.");

            _mirror.SetReal(axisBufferIndex, variableName, value);
            _mirror.FlushReal(_api, variableName);
            return Task.CompletedTask;
          },
          cancellationToken,
          _options.DefaultJobTimeout);

  public Task WriteIndexedGlobalIntAsync(
      int axisBufferIndex,
      string variableName,
      int value,
      CancellationToken cancellationToken = default) =>
      _queue.EnqueueAsync(
          _ =>
          {
            if (!_connected)
              throw new InvalidOperationException("Not connected.");

            _mirror.SetInt(axisBufferIndex, variableName, value);
            _mirror.FlushInt(_api, variableName);
            return Task.CompletedTask;
          },
          cancellationToken,
          _options.DefaultJobTimeout);

  public Task PulseIndexedCommandAsync(
      int axisBufferIndex,
      string commandVariableName,
      CancellationToken cancellationToken = default) =>
      _queue.EnqueueAsync(
          _ =>
          {
            if (!_connected)
              throw new InvalidOperationException("Not connected.");

            if (string.Equals(
                    commandVariableName,
                    MotionVariableNames.RdHaltCmd,
                    StringComparison.OrdinalIgnoreCase))
            {
              _api.Halt(ToAxis(axisBufferIndex));
              return Task.CompletedTask;
            }

            _mirror.PulseIntAndFlush(_api, axisBufferIndex, commandVariableName);
            return Task.CompletedTask;
          },
          cancellationToken,
          _options.DefaultJobTimeout);

  public Task HaltAxisAsync(int axisIndex, CancellationToken cancellationToken = default) =>
      _queue.EnqueueAsync(
          _ =>
          {
            if (!_connected)
              throw new InvalidOperationException("Not connected.");

            _api.Halt(ToAxis(axisIndex));
            return Task.CompletedTask;
          },
          cancellationToken,
          _options.DefaultJobTimeout);

  public Task PulseCommandAsync(
      string commandVariableName,
      CancellationToken cancellationToken = default) =>
      PulseIndexedCommandAsync(0, commandVariableName, cancellationToken);

  public Task<double> ReadAxisPositionAsync(
      int axisIndex,
      CancellationToken cancellationToken = default) =>
      _queue.EnqueueAsync(
          _ =>
          {
            if (!_connected)
              throw new InvalidOperationException("Not connected.");

            double p = _api.GetFPosition(ToAxis(axisIndex));
            return Task.FromResult(p);
          },
          cancellationToken,
          _options.DefaultJobTimeout);

  public Task<bool> ReadAxisAtHomeAsync(
      int axisIndex,
      CancellationToken cancellationToken = default) =>
      _queue.EnqueueAsync(
          _ =>
          {
            if (!_connected)
              throw new InvalidOperationException("Not connected.");

            MotorStates st = _api.GetMotorState(ToAxis(axisIndex));
            const MotorStates homeMask = (MotorStates)0x00040000;
            return Task.FromResult((st & homeMask) != 0);
          },
          cancellationToken,
          _options.DefaultJobTimeout);

  public Task<AxisMonitorState> ReadAxisMonitorStateAsync(
      int axisIndex,
      CancellationToken cancellationToken = default) =>
      _queue.EnqueueAsync(
          _ =>
          {
            if (!_connected)
              throw new InvalidOperationException("Not connected.");

            MotorStates st = _api.GetMotorState(ToAxis(axisIndex));
            const MotorStates move = (MotorStates)0x00000001;
            const MotorStates fault = (MotorStates)0x00000040;
            const MotorStates posLim = (MotorStates)0x00000800;
            const MotorStates negLim = (MotorStates)0x00001000;
            const MotorStates home = (MotorStates)0x00040000;
            return Task.FromResult(
                new AxisMonitorState(
                    AtHome: (st & home) != 0,
                    IsMoving: (st & move) != 0,
                    Fault: (st & fault) != 0,
                    PlusLimit: (st & posLim) != 0,
                    MinusLimit: (st & negLim) != 0));
          },
          cancellationToken,
          _options.DefaultJobTimeout);

  public async Task WaitUntilAxisHomeAsync(
      int axisIndex,
      CancellationToken cancellationToken = default)
  {
    while (true)
    {
      if (await ReadAxisAtHomeAsync(axisIndex, cancellationToken).ConfigureAwait(false))
        return;
      await Task.Delay(20, cancellationToken).ConfigureAwait(false);
    }
  }

  public Task StartJogAsync(
      int axisBufferIndex,
      bool positive,
      double velocity,
      CancellationToken cancellationToken = default) =>
      _queue.EnqueueAsync(
          _ =>
          {
            if (!_connected)
              throw new InvalidOperationException("Not connected.");

            double v = positive ? Math.Abs(velocity) : -Math.Abs(velocity);
            _mirror.SetReal(axisBufferIndex, MotionVariableNames.PcAcsVelocity, v);
            _mirror.FlushReal(_api, MotionVariableNames.PcAcsVelocity);
            string cmd = positive
                ? MotionVariableNames.RdPJogCmd
                : MotionVariableNames.RdNJogCmd;
            if (positive)
            {
              _mirror.SetInt(axisBufferIndex, MotionVariableNames.RdNJogCmd, 0);
              _mirror.FlushInt(_api, MotionVariableNames.RdNJogCmd);
              _mirror.SetInt(axisBufferIndex, MotionVariableNames.RdPJogCmd, 1);
              _mirror.FlushInt(_api, MotionVariableNames.RdPJogCmd);
            }
            else
            {
              _mirror.SetInt(axisBufferIndex, MotionVariableNames.RdPJogCmd, 0);
              _mirror.FlushInt(_api, MotionVariableNames.RdPJogCmd);
              _mirror.SetInt(axisBufferIndex, MotionVariableNames.RdNJogCmd, 1);
              _mirror.FlushInt(_api, MotionVariableNames.RdNJogCmd);
            }

            return Task.CompletedTask;
          },
          cancellationToken,
          _options.DefaultJobTimeout);

  public Task StopJogAsync(
      int axisBufferIndex,
      CancellationToken cancellationToken = default) =>
      _queue.EnqueueAsync(
          _ =>
          {
            if (!_connected)
              throw new InvalidOperationException("Not connected.");

            _mirror.SetInt(axisBufferIndex, MotionVariableNames.RdPJogCmd, 0);
            _mirror.FlushInt(_api, MotionVariableNames.RdPJogCmd);
            _mirror.SetInt(axisBufferIndex, MotionVariableNames.RdNJogCmd, 0);
            _mirror.FlushInt(_api, MotionVariableNames.RdNJogCmd);
            return Task.CompletedTask;
          },
          cancellationToken,
          _options.DefaultJobTimeout);

  /// <summary>One read of all PC→ACS globals per connection (Connect or first monitoring on).</summary>
  private void TrySeedMirrorFromController()
  {
    if (_mirrorSeeded || !_connected)
      return;
    _mirror.SeedFromController(_api);
    _mirrorSeeded = true;
  }

  private static Axis ToAxis(int axisIndex)
  {
    if ((uint)axisIndex > (uint)Axis.ACSC_AXIS_63)
      throw new ArgumentOutOfRangeException(nameof(axisIndex));

    return (Axis)axisIndex;
  }

  public ValueTask DisposeAsync()
  {
    try
    {
      if (_connected)
        _api.CloseComm();
    }
    catch
    {
    }

    _connected = false;
    _monitoring = false;
    _mirrorSeeded = false;
    return _queue.DisposeAsync();
  }
}
