using System.Buffers.Binary;

namespace ConsoleRoguelike.Networking.Framing;

/// <summary>
/// Messages on a stream of bytes: each one is a 4-byte little-endian length followed by that many bytes.
/// A length beyond the limit breaks the protocol, so the other side can't make this one allocate huge buffers.
/// </summary>
public static class MessageFraming
{
    public const int HeaderSize = 4;

    public static async Task WriteFrameAsync(Stream stream, byte[] payload, CancellationToken cancellationToken = default)
    {
        byte[] frame = new byte[HeaderSize + payload.Length];
        BinaryPrimitives.WriteInt32LittleEndian(frame, payload.Length);
        payload.CopyTo(frame, HeaderSize);
        await stream.WriteAsync(frame, cancellationToken);
        await stream.FlushAsync(cancellationToken);
    }

    /// <summary>
    /// The next message, or null when the stream ended cleanly between two messages.
    /// </summary>
    /// <exception cref="EndOfStreamException">The stream ended in the middle of a message.</exception>
    /// <exception cref="ProtocolException">The length is negative or beyond <paramref name="maxSize"/>.</exception>
    public static async Task<byte[]> ReadFrameAsync(Stream stream, int maxSize, CancellationToken cancellationToken = default)
    {
        byte[] header = new byte[HeaderSize];
        int headerRead = await ReadAsMuchAsPossibleAsync(stream, header, cancellationToken);
        if (headerRead == 0)
            return null;
        if (headerRead < HeaderSize)
            throw new EndOfStreamException("The stream ended in the middle of a message header");

        int length = BinaryPrimitives.ReadInt32LittleEndian(header);
        if (length < 0 || length > maxSize)
            throw new ProtocolException($"A message of {length} bytes is beyond the limit of {maxSize}");

        byte[] payload = new byte[length];
        if (await ReadAsMuchAsPossibleAsync(stream, payload, cancellationToken) < length)
            throw new EndOfStreamException("The stream ended in the middle of a message");

        return payload;
    }

    private static async Task<int> ReadAsMuchAsPossibleAsync(Stream stream, byte[] buffer, CancellationToken cancellationToken)
    {
        int total = 0;
        while (total < buffer.Length)
        {
            int read = await stream.ReadAsync(buffer.AsMemory(total), cancellationToken);
            if (read == 0)
                break;
            total += read;
        }
        return total;
    }
}
