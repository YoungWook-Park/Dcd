using System.Buffers.Binary;

namespace Vcd.Plc.Map;

/// <summary>Little-endian fixed frame: header + 16 bit bytes + 32 words.</summary>
public static class PlcMapSerializer
{
  public static byte[] Serialize(PlcMapState state, uint sequence)
  {
    var buffer = new byte[PlcMapLayout.FrameByteLength];
    WriteTo(state, sequence, buffer);
    return buffer;
  }

  public static void WriteTo(PlcMapState state, uint sequence, Span<byte> destination)
  {
    if (destination.Length < PlcMapLayout.FrameByteLength)
      throw new ArgumentException("destination too small", nameof(destination));

    BinaryPrimitives.WriteUInt32LittleEndian(destination, PlcMapLayout.Magic);
    BinaryPrimitives.WriteUInt16LittleEndian(destination[4..], PlcMapLayout.FormatVersion);
    BinaryPrimitives.WriteUInt16LittleEndian(destination[6..], 0);
    BinaryPrimitives.WriteUInt32LittleEndian(destination[8..], sequence);
    state.BitBytes.AsSpan().CopyTo(destination[PlcMapLayout.HeaderByteLength..]);

    int wOff = PlcMapLayout.HeaderByteLength + PlcMapLayout.BitByteLength;
    for (int i = 0; i < PlcMapLayout.WordCount; i++)
      BinaryPrimitives.WriteUInt16LittleEndian(destination[(wOff + i * 2)..], state.Words[i]);
  }

  /// <summary>Parses frame into a new state; returns false if invalid.</summary>
  public static bool TryDeserialize(
      ReadOnlySpan<byte> source,
      out PlcMapState? state,
      out uint sequence)
  {
    state = null;
    sequence = 0;
    if (source.Length < PlcMapLayout.FrameByteLength)
      return false;

    if (BinaryPrimitives.ReadUInt32LittleEndian(source) != PlcMapLayout.Magic)
      return false;

    if (BinaryPrimitives.ReadUInt16LittleEndian(source[4..]) != PlcMapLayout.FormatVersion)
      return false;

    sequence = BinaryPrimitives.ReadUInt32LittleEndian(source[8..]);
    state = new PlcMapState();
    source.Slice(PlcMapLayout.HeaderByteLength, PlcMapLayout.BitByteLength)
        .CopyTo(state.BitBytes);

    int wOff = PlcMapLayout.HeaderByteLength + PlcMapLayout.BitByteLength;
    for (int i = 0; i < PlcMapLayout.WordCount; i++)
      state.Words[i] = BinaryPrimitives.ReadUInt16LittleEndian(source[(wOff + i * 2)..]);

    return true;
  }
}
