namespace Vcd.Equipment.Core.Sequence;

public interface ISequenceStep
{
  string Id { get; }

  Task<StepResult> ExecuteAsync(SequenceContext context);
}
