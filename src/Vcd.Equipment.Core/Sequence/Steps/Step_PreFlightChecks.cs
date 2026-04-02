using Vcd.Contracts.Define;
using Vcd.Equipment.Core.Sequence;

namespace Vcd.Equipment.Core.Sequence.Steps;

/// <summary>Auto main preflight (SPEC_Sequence_Engine §3).</summary>
public sealed class Step_PreFlightChecks : ISequenceStep
{
  public string Id => SequenceDef.Step_PreFlightChecks;

  public Task<StepResult> ExecuteAsync(SequenceContext context)
  {
    if (context.CancellationToken.IsCancellationRequested)
      return Task.FromResult(StepResult.Cancelled());

    if (!context.Environment.IsPlcConnected)
    {
      return Task.FromResult(
          StepResult.Fail("PLC link / communication not OK."));
    }

    EquipmentSnapshot snap = context.Environment.GetEquipmentSnapshot();

    if (!snap.LowerAtReady || !snap.UpperAtReady)
    {
      return Task.FromResult(
          StepResult.Fail("Lower/upper chamber not at ready."));
    }

    if (!snap.LowStageVacSensor || !snap.HighStageVacSensor)
    {
      return Task.FromResult(
          StepResult.Fail("Stage vacuum sensors not satisfied."));
    }

    context.Log.Write(Id, "Preflight OK.");
    return Task.FromResult(StepResult.Ok());
  }
}
