namespace Vcd.Equipment.Core.Sequence;

public readonly record struct StepResult(StepOutcome Outcome, string? Message = null)
{
  public static StepResult Ok() => new(StepOutcome.Succeeded);

  public static StepResult Fail(string message) =>
      new(StepOutcome.Failed, message);

  public static StepResult Cancelled(string? message = null) =>
      new(StepOutcome.Cancelled, message);
}
