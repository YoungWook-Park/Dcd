namespace Vcd.Equipment.Core.Sequence;

public sealed class DefaultModelFlowDescriptor : IModelFlowDescriptor
{
  public DefaultModelFlowDescriptor(
      string modelId = "Default",
      bool skipPeel = false,
      double bondTimeoutScale = 1.0,
      double? upperBondLimitMm = null,
      int? activeRecipeId = null)
  {
    ModelId = modelId;
    SkipPeel = skipPeel;
    BondTimeoutScale = bondTimeoutScale;
    UpperBondLimitMm = upperBondLimitMm;
    ActiveRecipeId = activeRecipeId;
  }

  public string ModelId { get; }

  public bool SkipPeel { get; }

  public double BondTimeoutScale { get; }

  public double? UpperBondLimitMm { get; }

  public int? ActiveRecipeId { get; }
}
