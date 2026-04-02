using System.Threading.Channels;

namespace Vcd.Motion.SpiiPlus;

internal abstract class MotionWork
{
  public abstract Task RunOnceAsync();
}

internal sealed class MotionWorkUnit : MotionWork
{
  private readonly Func<CancellationToken, Task> _operation;
  private readonly TaskCompletionSource _done;
  private readonly CancellationToken _parentCancellation;
  private readonly TimeSpan _operationTimeout;

  public MotionWorkUnit(
      Func<CancellationToken, Task> operation,
      TaskCompletionSource done,
      CancellationToken parentCancellation,
      TimeSpan operationTimeout)
  {
    _operation = operation;
    _done = done;
    _parentCancellation = parentCancellation;
    _operationTimeout = operationTimeout;
  }

  public override async Task RunOnceAsync()
  {
    try
    {
      using var opCts = CancellationTokenSource.CreateLinkedTokenSource(
          _parentCancellation);
      opCts.CancelAfter(_operationTimeout);
      await _operation(opCts.Token).ConfigureAwait(false);
      _done.TrySetResult();
    }
    catch (Exception ex)
    {
      _done.TrySetException(ex);
    }
  }
}

internal sealed class MotionWorkWithResult<T> : MotionWork
{
  private readonly Func<CancellationToken, Task<T>> _operation;
  private readonly TaskCompletionSource<T> _done;
  private readonly CancellationToken _parentCancellation;
  private readonly TimeSpan _operationTimeout;

  public MotionWorkWithResult(
      Func<CancellationToken, Task<T>> operation,
      TaskCompletionSource<T> done,
      CancellationToken parentCancellation,
      TimeSpan operationTimeout)
  {
    _operation = operation;
    _done = done;
    _parentCancellation = parentCancellation;
    _operationTimeout = operationTimeout;
  }

  public override async Task RunOnceAsync()
  {
    try
    {
      using var opCts = CancellationTokenSource.CreateLinkedTokenSource(
          _parentCancellation);
      opCts.CancelAfter(_operationTimeout);
      T value = await _operation(opCts.Token).ConfigureAwait(false);
      _done.TrySetResult(value);
    }
    catch (Exception ex)
    {
      _done.TrySetException(ex);
    }
  }
}

/// <summary>Single background worker for SPiiPlus API calls.</summary>
internal sealed class MotionJobQueue : IAsyncDisposable
{
  private readonly Channel<MotionWork> _channel =
      Channel.CreateUnbounded<MotionWork>(new UnboundedChannelOptions
      {
        SingleReader = true,
        SingleWriter = false,
      });

  private readonly CancellationTokenSource _disposeCts = new();
  private readonly Task _worker;

  internal MotionJobQueue()
  {
    _worker = Task.Run(ProcessLoopAsync);
  }

  internal Task EnqueueAsync(
      Func<CancellationToken, Task> operation,
      CancellationToken cancellationToken,
      TimeSpan operationTimeout)
  {
    var tcs = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
    var work = new MotionWorkUnit(
        operation,
        tcs,
        cancellationToken,
        operationTimeout);
    if (!_channel.Writer.TryWrite(work))
      tcs.TrySetException(new InvalidOperationException("Motion queue is closed."));
    return tcs.Task;
  }

  internal Task<T> EnqueueAsync<T>(
      Func<CancellationToken, Task<T>> operation,
      CancellationToken cancellationToken,
      TimeSpan operationTimeout)
  {
    var tcs = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
    var work = new MotionWorkWithResult<T>(
        operation,
        tcs,
        cancellationToken,
        operationTimeout);
    if (!_channel.Writer.TryWrite(work))
      tcs.TrySetException(new InvalidOperationException("Motion queue is closed."));
    return tcs.Task;
  }

  private async Task ProcessLoopAsync()
  {
    try
    {
      await foreach (MotionWork work in _channel.Reader.ReadAllAsync(_disposeCts.Token)
                         .ConfigureAwait(false))
      {
        await work.RunOnceAsync().ConfigureAwait(false);
      }
    }
    catch (OperationCanceledException) when (_disposeCts.IsCancellationRequested)
    {
    }
  }

  public async ValueTask DisposeAsync()
  {
    _disposeCts.Cancel();
    _channel.Writer.Complete();
    try
    {
      await _worker.ConfigureAwait(false);
    }
    catch (OperationCanceledException)
    {
    }

    _disposeCts.Dispose();
  }
}
