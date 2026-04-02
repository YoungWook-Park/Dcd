namespace Vcd.Equipment.Core.Sequence;

public sealed class SequenceManager
{
  private readonly SequenceGraphExecutor _executor;

  public SequenceManager(SequenceDefinitionStore store, SequenceStepRegistry registry)
  {
    _executor = new SequenceGraphExecutor(store, registry);
  }

  public Task<SequenceRunResult> RunAsync(
      string definitionId,
      IModelFlowDescriptor model,
      ISequenceEnvironment environment,
      ICycleLog log,
      CancellationToken cancellationToken,
      IReadOnlyDictionary<string, object?>? startParameters = null)
  {
    var ctx = new SequenceContext(
        startParameters ?? new Dictionary<string, object?>(),
        cancellationToken,
        model,
        environment,
        log);

    return _executor.ExecuteDefinitionAsync(definitionId, ctx, null, cancellationToken);
  }
}
