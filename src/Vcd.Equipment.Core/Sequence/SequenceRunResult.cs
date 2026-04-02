namespace Vcd.Equipment.Core.Sequence;

public readonly record struct SequenceRunResult(
  bool IsSuccess,
  string? ErrorMessage,
  string? FailedStepId)
{
  public static SequenceRunResult Ok() => new(true, null, null);

  public static SequenceRunResult Fail(string? stepId, string message) =>
      new(false, message, stepId);
}
