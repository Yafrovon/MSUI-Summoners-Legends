using System.Buffers.Binary;

namespace ScrollsAndSlots.Game.Core;

public static class CoopFraming
{
    public static async Task<CoopMessage> Read(Stream stream, CancellationToken cancellation = default)
    {
        byte[] header = new byte[4];
        await stream.ReadExactlyAsync(header, cancellation).ConfigureAwait(false);
        int length = BinaryPrimitives.ReadInt32BigEndian(header);
        if (length is < 1 or > CoopCodec.MaximumFrameBytes) throw new InvalidDataException("Private room frame exceeds its limit.");
        byte[] payload = new byte[length];
        await stream.ReadExactlyAsync(payload, cancellation).ConfigureAwait(false);
        return CoopCodec.Decode(payload);
    }
    public static async Task Write(Stream stream, CoopMessage message, CancellationToken cancellation = default)
    {
        byte[] data = CoopCodec.Encode(message), header = new byte[4];
        BinaryPrimitives.WriteInt32BigEndian(header, data.Length);
        await stream.WriteAsync(header, cancellation).ConfigureAwait(false);
        await stream.WriteAsync(data, cancellation).ConfigureAwait(false);
        await stream.FlushAsync(cancellation).ConfigureAwait(false);
    }
}
