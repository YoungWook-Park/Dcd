namespace Vcd.Motion.SpiiPlus;

/// <summary>
/// In-memory motion gateway for dev without ACS SDK (SPEC_Motion_SpiiPlus §10, §9).
/// Mirrors PC global arrays in <see cref="MotionPcGlobalMirror"/> (full-vector semantics, no bus).
/// </summary>
public sealed class StubMotionGateway : IMotionGateway, IAsyncDisposable
{
  private readonly MotionOptions _options;
  private readonly MotionJobQueue _queue = new();
  private readonly MotionPcGlobalMirror _mirror;
  private volatile bool _connected;
  private volatile bool _monitoring;
  private bool _mirrorSeeded;
  private readonly double[] _positions;
  private readonly bool[] _atHome;
  private readonly Dictionary<int, CancellationTokenSource> _jogPlus = new();
  private readonly Dictionary<int, CancellationTokenSource> _jogMinus = new();
  private readonly object _sync = new();

  public StubMotionGateway(MotionOptions? options = null)
  {
    _options = options ?? new MotionOptions();
    _mirror = new MotionPcGlobalMirror(_options.GlobalArrayLength);
    int n = Math.Max(1, _options.AxisCount);
    _positions = new double[n];
    _atHome = new bool[n];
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

          _connected = true;
          TrySeedMirrorStub();
          return Task.CompletedTask;
        },
        cancellationToken,
        _options.ConnectTimeout);
  }

  public Task DisconnectAsync(CancellationToken cancellationToken = default) =>
      _queue.EnqueueAsync(
          _ =>
          {
            StopAllJogLocked();
            _monitoring = false;
            _connected = false;
            _mirrorSeeded = false;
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
            _monitoring = enabled;
            if (enabled)
              TrySeedMirrorStub();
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

            ThrowIfMirrorAxis(axisBufferIndex);
            lock (_sync)
              _mirror.SetReal(axisBufferIndex, variableName, value);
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

            ThrowIfMirrorAxis(axisBufferIndex);
            lock (_sync)
            {
              _mirror.SetInt(axisBufferIndex, variableName, value);
              if (IsJogVariable(variableName))
                SyncJogFromMirror(axisBufferIndex);
            }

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

            ThrowIfMirrorAxis(axisBufferIndex);
            lock (_sync)
            {
              if (string.Equals(
                      commandVariableName,
                      MotionVariableNames.RdHaltCmd,
                      StringComparison.OrdinalIgnoreCase))
              {
                CancelJogForAxis(axisBufferIndex);
                return Task.CompletedTask;
              }

              _mirror.PulseIntShadowOnly(axisBufferIndex, commandVariableName);

              if (string.Equals(commandVariableName, MotionVariableNames.RdHomeCmd, StringComparison.OrdinalIgnoreCase))
              {
                if (IsSimulatedAxis(axisBufferIndex))
                {
                  _atHome[axisBufferIndex] = true;
                  _positions[axisBufferIndex] = 0;
                }

                return Task.CompletedTask;
              }

              if (string.Equals(commandVariableName, MotionVariableNames.RdIncCmd, StringComparison.OrdinalIgnoreCase))
              {
                if (IsSimulatedAxis(axisBufferIndex))
                  _positions[axisBufferIndex] += _mirror.PcAcsDistance[axisBufferIndex];
                return Task.CompletedTask;
              }

              if (string.Equals(commandVariableName, MotionVariableNames.RdAbsCmd, StringComparison.OrdinalIgnoreCase))
              {
                if (IsSimulatedAxis(axisBufferIndex))
                  _positions[axisBufferIndex] = _mirror.PcAcsDistance[axisBufferIndex];
                return Task.CompletedTask;
              }
            }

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

            ThrowIfMirrorAxis(axisIndex);
            lock (_sync)
            {
              CancelJogForAxis(axisIndex);
              if (IsSimulatedAxis(axisIndex))
              {
                _mirror.SetInt(axisIndex, MotionVariableNames.RdPJogCmd, 0);
                _mirror.SetInt(axisIndex, MotionVariableNames.RdNJogCmd, 0);
              }
            }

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
            ThrowIfSimulatedAxis(axisIndex);
            lock (_sync)
              return Task.FromResult(_positions[axisIndex]);
          },
          cancellationToken,
          _options.DefaultJobTimeout);

  public Task<bool> ReadAxisAtHomeAsync(
      int axisIndex,
      CancellationToken cancellationToken = default) =>
      _queue.EnqueueAsync(
          _ =>
          {
            ThrowIfSimulatedAxis(axisIndex);
            lock (_sync)
              return Task.FromResult(_atHome[axisIndex]);
          },
          cancellationToken,
          _options.DefaultJobTimeout);

  public Task<AxisMonitorState> ReadAxisMonitorStateAsync(
      int axisIndex,
      CancellationToken cancellationToken = default) =>
      _queue.EnqueueAsync(
          _ =>
          {
            ThrowIfSimulatedAxis(axisIndex);
            lock (_sync)
            {
              bool home = _atHome[axisIndex];
              bool moving = _jogPlus.ContainsKey(axisIndex) || _jogMinus.ContainsKey(axisIndex);
              return Task.FromResult(
                  new AxisMonitorState(home, moving, Fault: false, PlusLimit: false, MinusLimit: false));
            }
          },
          cancellationToken,
          _options.DefaultJobTimeout);

  public async Task WaitUntilAxisHomeAsync(
      int axisIndex,
      CancellationToken cancellationToken = default)
  {
    ThrowIfSimulatedAxis(axisIndex);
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

            ThrowIfMirrorAxis(axisBufferIndex);
            double v = positive ? Math.Abs(velocity) : -Math.Abs(velocity);
            lock (_sync)
            {
              _mirror.SetReal(axisBufferIndex, MotionVariableNames.PcAcsVelocity, v);
              if (positive)
              {
                _mirror.SetInt(axisBufferIndex, MotionVariableNames.RdNJogCmd, 0);
                _mirror.SetInt(axisBufferIndex, MotionVariableNames.RdPJogCmd, 1);
              }
              else
              {
                _mirror.SetInt(axisBufferIndex, MotionVariableNames.RdPJogCmd, 0);
                _mirror.SetInt(axisBufferIndex, MotionVariableNames.RdNJogCmd, 1);
              }

              SyncJogFromMirror(axisBufferIndex);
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

            ThrowIfMirrorAxis(axisBufferIndex);
            lock (_sync)
            {
              _mirror.SetInt(axisBufferIndex, MotionVariableNames.RdPJogCmd, 0);
              _mirror.SetInt(axisBufferIndex, MotionVariableNames.RdNJogCmd, 0);
              SyncJogFromMirror(axisBufferIndex);
            }

            return Task.CompletedTask;
          },
          cancellationToken,
          _options.DefaultJobTimeout);

  private static bool IsJogVariable(string variableName) =>
      string.Equals(variableName, MotionVariableNames.RdPJogCmd, StringComparison.Ordinal)
      || string.Equals(variableName, MotionVariableNames.RdNJogCmd, StringComparison.Ordinal);

  private bool IsSimulatedAxis(int axisIndex) => (uint)axisIndex < (uint)_positions.Length;

  private void TrySeedMirrorStub()
  {
    if (_mirrorSeeded || !_connected)
      return;
    _mirrorSeeded = true;
  }

  private void SyncJogFromMirror(int axis)
  {
    if (!IsSimulatedAxis(axis))
      return;
    bool p = _mirror.RdPJogCmd[axis] != 0;
    bool n = _mirror.RdNJogCmd[axis] != 0;
    if (p)
    {
      SetJogBit(axis, positive: false, active: false);
      SetJogBit(axis, positive: true, active: true);
    }
    else if (n)
    {
      SetJogBit(axis, positive: true, active: false);
      SetJogBit(axis, positive: false, active: true);
    }
    else
    {
      SetJogBit(axis, positive: true, active: false);
      SetJogBit(axis, positive: false, active: false);
    }
  }

  private void SetJogBit(int axis, bool positive, bool active)
  {
    Dictionary<int, CancellationTokenSource> dict = positive ? _jogPlus : _jogMinus;
    if (!active)
    {
      if (dict.Remove(axis, out CancellationTokenSource? cts))
      {
        cts.Cancel();
        cts.Dispose();
      }

      return;
    }

    if (dict.Remove(axis, out CancellationTokenSource? old))
    {
      old.Cancel();
      old.Dispose();
    }

    double vel = _mirror.PcAcsVelocity[axis];
    double step = vel * 0.02;
    if (!positive)
      step = -Math.Abs(step);
    else
      step = Math.Abs(step);

    var ctsNew = new CancellationTokenSource();
    dict[axis] = ctsNew;
    CancellationToken token = ctsNew.Token;
#pragma warning disable CS4014
    Task.Run(async () =>
    {
      try
      {
        while (!token.IsCancellationRequested)
        {
          await Task.Delay(20, token).ConfigureAwait(false);
          lock (_sync)
          {
            if ((uint)axis < (uint)_positions.Length)
              _positions[axis] += step;
          }
        }
      }
      catch (OperationCanceledException)
      {
      }
    }, token);
#pragma warning restore CS4014
  }

  private void CancelJogForAxis(int axis)
  {
    SetJogBit(axis, positive: true, active: false);
    SetJogBit(axis, positive: false, active: false);
  }

  private void StopAllJogLocked()
  {
    foreach (int axis in _jogPlus.Keys.ToArray())
      SetJogBit(axis, positive: true, active: false);
    foreach (int axis in _jogMinus.Keys.ToArray())
      SetJogBit(axis, positive: false, active: false);
  }

  private void ThrowIfMirrorAxis(int axisIndex)
  {
    if ((uint)axisIndex >= (uint)_mirror.Length)
      throw new ArgumentOutOfRangeException(nameof(axisIndex));
  }

  private void ThrowIfSimulatedAxis(int axisIndex)
  {
    if ((uint)axisIndex >= (uint)_positions.Length)
      throw new ArgumentOutOfRangeException(nameof(axisIndex));
  }

  public ValueTask DisposeAsync()
  {
    lock (_sync)
      StopAllJogLocked();
    return _queue.DisposeAsync();
  }
}
