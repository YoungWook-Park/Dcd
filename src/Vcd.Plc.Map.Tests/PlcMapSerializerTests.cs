namespace Vcd.Plc.Map.Tests;

public class PlcMapSerializerTests
{
  [Fact]
  public void Serialize_deserialize_roundtrip_preserves_bits_and_words()
  {
    var original = new PlcMapState();
    PlcMapStateHelpers.SetBit(original.BitBytes, PlcBits.DI_EStop_OK, true);
    PlcMapStateHelpers.SetBit(original.BitBytes, PlcBits.DO_VacPumpRequest, true);
    original.Words[PlcWords.AI_ChamberPressure_kPa_x100] = 5000;
    original.Words[PlcWords.AO_ESC_VoltageSet_x100] = 1200;

    byte[] frame = PlcMapSerializer.Serialize(original, 7);
    Assert.Equal(PlcMapLayout.FrameByteLength, frame.Length);

    bool ok = PlcMapSerializer.TryDeserialize(frame, out PlcMapState? copy, out uint seq);
    Assert.True(ok);
    Assert.NotNull(copy);
    Assert.Equal(7u, seq);
    Assert.Equal(original.BitBytes, copy!.BitBytes);
    Assert.Equal(original.Words, copy.Words);
  }

  [Fact]
  public void TryDeserialize_rejects_wrong_magic()
  {
    var frame = new byte[PlcMapLayout.FrameByteLength];
    bool ok = PlcMapSerializer.TryDeserialize(frame, out _, out _);
    Assert.False(ok);
  }

  [Fact]
  public void TryDeserialize_rejects_short_buffer()
  {
    bool ok = PlcMapSerializer.TryDeserialize(
        new byte[PlcMapLayout.FrameByteLength - 1],
        out _,
        out _);
    Assert.False(ok);
  }
}
