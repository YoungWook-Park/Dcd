namespace Vcd.Equipment.Core.Sequence;

/// <summary>Cycle / block logging (CSV logger can implement later).</summary>
public interface ICycleLog
{
  void Write(string blockName, string message);
}
