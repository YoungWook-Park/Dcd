namespace Vcd.Equipment.Core.Sequence;

public sealed class SequenceContext
{
  public SequenceContext(
      IReadOnlyDictionary<string, object?> startParameters,
      CancellationToken cancellationToken,
      IModelFlowDescriptor model,
      ISequenceEnvironment environment,
      ICycleLog log)
  {
    StartParameters = startParameters;
    CancellationToken = cancellationToken;
    Model = model;
    Environment = environment;
    Log = log;
  }

  public IReadOnlyDictionary<string, object?> StartParameters { get; }

  public string? PreviousStepId { get; set; }

  public StepResult? PreviousStepResult { get; set; }

  public CancellationToken CancellationToken { get; }

  public IModelFlowDescriptor Model { get; }

  public ISequenceEnvironment Environment { get; }

  public ICycleLog Log { get; }

  /// <summary>Parallel branches must not share mutable step history.</summary>
  public SequenceContext BranchForParallel() =>
      new(StartParameters, CancellationToken, Model, Environment, Log);
}
