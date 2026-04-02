namespace Vcd.Plc.Map;

/// <summary>Copies WPF-owned DO bytes and AO words into a shared map image.</summary>
public static class PlcMapMerge
{
  /// <summary>B3..B5 byte indices in <see cref="PlcMapState.BitBytes"/>.</summary>
  private const int DoByteStart = 3;

  private const int DoByteCount = 3;

  private const int AoWordStart = 20;

  private const int AoWordCount = 12;

  public static void CopyWpfOutputs(PlcMapState from, PlcMapState to)
  {
    from.BitBytes.AsSpan(DoByteStart, DoByteCount)
        .CopyTo(to.BitBytes.AsSpan(DoByteStart, DoByteCount));
    from.Words.AsSpan(AoWordStart, AoWordCount)
        .CopyTo(to.Words.AsSpan(AoWordStart, AoWordCount));
  }
}
