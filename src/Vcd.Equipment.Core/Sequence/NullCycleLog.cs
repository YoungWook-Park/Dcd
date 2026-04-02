namespace Vcd.Equipment.Core.Sequence;

public sealed class NullCycleLog : ICycleLog
{
  public void Write(string blockName, string message)
  {
  }
}
