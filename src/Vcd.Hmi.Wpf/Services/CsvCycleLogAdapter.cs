using Vcd.Equipment.Core.Sequence;
using Vcd.Equipment.Logging;

namespace Vcd.Hmi.Wpf.Services;

/// <summary>Bridges <see cref="ICycleLog"/> to CSV writer for the sequence engine.</summary>
public sealed class CsvCycleLogAdapter : ICycleLog
{
  private readonly CsvLogWriter _writer;

  public CsvCycleLogAdapter(CsvLogWriter writer)
  {
    _writer = writer;
  }

  public void Write(string blockName, string message) =>
      _writer.Write(CsvLogLevel.Information, blockName, message);
}
