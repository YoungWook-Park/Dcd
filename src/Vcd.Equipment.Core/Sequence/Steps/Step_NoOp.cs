using Vcd.Contracts.Define;
using Vcd.Equipment.Core.Sequence;

namespace Vcd.Equipment.Core.Sequence.Steps;

/// <summary>Placeholder until real semi/auto steps exist.</summary>
public sealed class Step_NoOp : ISequenceStep
{
  public Step_NoOp(string id = SequenceDef.Step_NoOp)
  {
    Id = id;
  }

  public string Id { get; }

  public Task<StepResult> ExecuteAsync(SequenceContext context)
  {
    context.Log.Write(Id, "No-op.");
    return Task.FromResult(StepResult.Ok());
  }
}
