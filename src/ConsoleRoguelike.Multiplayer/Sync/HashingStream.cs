using System.Security.Cryptography;

namespace ConsoleRoguelike.Multiplayer.Sync;

/// <summary>
/// A stream that only feeds what is written to it into a hash, without the blocks and the asynchronous steps of a CryptoStream.
/// </summary>
internal class HashingStream : Stream
{
    private readonly IncrementalHash _hash;

    public HashingStream(IncrementalHash hash)
    {
        _hash = hash ?? throw new ArgumentNullException(nameof(hash));
    }

    public override bool CanRead => false;
    public override bool CanSeek => false;
    public override bool CanWrite => true;
    public override long Length => throw new NotSupportedException();

    public override long Position
    {
        get => throw new NotSupportedException();
        set => throw new NotSupportedException();
    }

    public override void Write(byte[] buffer, int offset, int count)
    {
        _hash.AppendData(buffer, offset, count);
    }

    public override void Write(ReadOnlySpan<byte> buffer)
    {
        _hash.AppendData(buffer);
    }

    public override void Flush()
    {

    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        throw new NotSupportedException();
    }

    public override long Seek(long offset, SeekOrigin origin)
    {
        throw new NotSupportedException();
    }

    public override void SetLength(long value)
    {
        throw new NotSupportedException();
    }
}
