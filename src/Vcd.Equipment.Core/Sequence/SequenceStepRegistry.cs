namespace Vcd.Equipment.Core.Sequence;

public sealed class SequenceStepRegistry
{
  private readonly Dictionary<string, ISequenceStep> _steps =
      new(StringComparer.OrdinalIgnoreCase);

  public void Register(ISequenceStep step)
  {
    _steps[step.Id] = step;
  }

  public bool TryGet(string stepId, out ISequenceStep? step) =>
      _steps.TryGetValue(stepId, out step);

  public ISequenceStep GetRequired(string stepId)
  {
    if (!TryGet(stepId, out ISequenceStep? step) || step is null)
      throw new KeyNotFoundException($"Unknown sequence step: {stepId}");
    return step;
  }
}
