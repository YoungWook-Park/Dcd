namespace Vcd.Plc.Map;

/// <summary>
/// Fixed binary frame for PLC map snapshot (Little-endian). See SPEC_Control_IO.
/// </summary>
public static class PlcMapLayout
{
  /// <summary>Frame magic: 'V','C','D', format minor.</summary>
  public const uint Magic = 0x01444356;

  public const ushort FormatVersion = 1;

  /// <summary>128 bits (B0..B7+ reserve).</summary>
  public const int BitByteLength = 16;

  public const int WordCount = 32;

  public const int HeaderByteLength = 12;

  public static int FrameByteLength =>
      HeaderByteLength + BitByteLength + WordCount * 2;
}
