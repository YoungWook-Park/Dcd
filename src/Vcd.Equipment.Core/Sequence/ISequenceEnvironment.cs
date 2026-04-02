namespace Vcd.Equipment.Core.Sequence;

/// <summary>PLC link and live snapshot for steps (SPEC_Sequence_Engine).</summary>
public interface ISequenceEnvironment
{
  bool IsPlcConnected { get; }

  EquipmentSnapshot GetEquipmentSnapshot();
}
