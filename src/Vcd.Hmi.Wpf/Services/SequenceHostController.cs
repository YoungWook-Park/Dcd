using Vcd.Equipment.Core.Sequence;
using Vcd.Equipment.Logging;

namespace Vcd.Hmi.Wpf.Services;

/// <summary>Sequence start/stop for operator shell (ROADMAP Phase 6).</summary>
public sealed class SequenceHostController
{
  private readonly SequenceManager _manager;
  private readonly ISequenceEnvironment _environment;
  private readonly ICycleLog _log;
  private CancellationTokenSource? _cts;

  public SequenceHostController(
      SequenceDefinitionStore definitions,
      ISequenceEnvironment environment,
      ICycleLog log,
      SequenceStepRegistry stepRegistry)
  {
    _manager = new SequenceManager(definitions, stepRegistry);
    _environment = environment;
    _log = log;
  }

  public bool IsRunning => _cts is not null && !_cts.Token.IsCancellationRequested;

  public async Task<SequenceRunResult> StartAsync(
      string definitionId,
      CancellationToken cancellationToken = default)
  {
    if (IsRunning)
      return SequenceRunResult.Fail(null, "Sequence already running.");

    _cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
    try
    {
      return await _manager.RunAsync(
          definitionId,
          new DefaultModelFlowDescriptor(),
          _environment,
          _log,
          _cts.Token).ConfigureAwait(false);
    }
    finally
    {
      _cts.Dispose();
      _cts = null;
    }
  }

  public void RequestStop() => _cts?.Cancel();
}
