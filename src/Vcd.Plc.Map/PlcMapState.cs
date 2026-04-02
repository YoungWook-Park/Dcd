namespace Vcd.Plc.Map;

/// <summary>Mutable bit/word image shared by serializer and simulator.</summary>
public sealed class PlcMapState
{
  public byte[] BitBytes { get; } = new byte[PlcMapLayout.BitByteLength];

  public ushort[] Words { get; } = new ushort[PlcMapLayout.WordCount];

  /// <summary>Safe defaults for bench / simulator (interlocks satisfied).</summary>
  public static PlcMapState CreateBenchDefaults()
  {
    var s = new PlcMapState();
    PlcMapStateHelpers.SetBit(s.BitBytes, PlcBits.DI_EStop_OK, true);
    PlcMapStateHelpers.SetBit(s.BitBytes, PlcBits.DI_DoorClosed, true);
    PlcMapStateHelpers.SetBit(s.BitBytes, PlcBits.DI_AirSupplyOK, true);
    PlcMapStateHelpers.SetBit(s.BitBytes, PlcBits.DI_UVW_HomeOK, true);
    PlcMapStateHelpers.SetBit(s.BitBytes, PlcBits.DI_LowerChamberAtReady, true);
    PlcMapStateHelpers.SetBit(s.BitBytes, PlcBits.DI_UpperChamberAtReady, true);
    PlcMapStateHelpers.SetBit(s.BitBytes, PlcBits.DI_AtAtmospheric, true);
    s.Words[PlcWords.AI_ChamberPressure_kPa_x100] = PlcSimulator.Atmosphere_kPa_x100;
    return s;
  }
}

/// <summary>Bit get/set on 128-bit byte array (LSB-first within each byte).</summary>
public static class PlcMapStateHelpers
{
  public static bool GetBit(ReadOnlySpan<byte> bits, int index)
  {
    int b = index >> 3;
    int m = index & 7;
    return (bits[b] & (1 << m)) != 0;
  }

  public static void SetBit(Span<byte> bits, int index, bool value)
  {
    int b = index >> 3;
    int m = index & 7;
    if (value)
      bits[b] |= (byte)(1 << m);
    else
      bits[b] &= (byte)~(1 << m);
  }
}
