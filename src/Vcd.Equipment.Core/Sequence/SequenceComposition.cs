using Vcd.Equipment.Core.Sequence.Steps;

namespace Vcd.Equipment.Core.Sequence;

public static class SequenceComposition
{
  public static void RegisterDefaultSteps(SequenceStepRegistry registry)
  {
    registry.Register(new Step_PreFlightChecks());
    registry.Register(new Step_NoOp());
  }

  public static SequenceStepRegistry CreateDefaultStepRegistry()
  {
    var registry = new SequenceStepRegistry();
    RegisterDefaultSteps(registry);
    return registry;
  }
}
