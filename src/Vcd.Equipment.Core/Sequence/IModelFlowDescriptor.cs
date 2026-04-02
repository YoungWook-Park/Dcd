namespace Vcd.Equipment.Core.Sequence;

/// <summary>Model/recipe-driven flags (SPEC_Model_Flow).</summary>
public interface IModelFlowDescriptor
{
  string ModelId { get; }

  bool SkipPeel { get; }

  /// <summary>Multiplier for bond-related timeouts (1.0 = default).</summary>
  double BondTimeoutScale { get; }

  /// <summary>Upper bond clearance for interlocks; null = use default limits.</summary>
  double? UpperBondLimitMm { get; }

  int? ActiveRecipeId { get; }
}
