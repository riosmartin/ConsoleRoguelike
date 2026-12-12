namespace ConsoleRoguelike.Networking.Transports;

/// <summary>
/// One end of an in-memory duplex connection: what it writes, the other end reads. Disposing it ends the stream for the other
/// end, whose reads then return 0, as a closed socket does.
/// </summary>
public class InMemoryStream : Stream
{
    private readonly BytePipe _incoming;
    private readonly BytePipe _outgoing;

    public override bool CanRead => true;
    public override bool CanWrite => true;
    public override bool CanSeek => false;
    public override long Length => throw new NotSupportedException();
    public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }

    private InMemoryStream(BytePipe incoming, BytePipe outgoing)
    {
        _incoming = incoming;
        _outgoing = outgoing;
    }

    public static (InMemoryStream First, InMemoryStream Second) CreatePair()
    {
        BytePipe firstToSecond = new BytePipe();
        BytePipe secondToFirst = new BytePipe();
        return (new InMemoryStream(secondToFirst, firstToSecond), new InMemoryStream(firstToSecond, secondToFirst));
    }

    public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
    {
        return _incoming.ReadAsync(buffer, cancellationToken);
    }

    public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        return ReadAsync(buffer.AsMemory(offset, count), cancellationToken).AsTask();
    }

    public override int Read(byte[] buffer, int offset, int count)
    {
        return ReadAsync(buffer.AsMemory(offset, count)).AsTask().GetAwaiter().GetResult();
    }

    public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        _outgoing.Write(buffer.Span);
        return ValueTask.CompletedTask;
    }

    public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
    {
        return WriteAsync(buffer.AsMemory(offset, count), cancellationToken).AsTask();
    }

    public override void Write(byte[] buffer, int offset, int count)
    {
        _outgoing.Write(buffer.AsSpan(offset, count));
    }

    public override void Flush()
    {

    }

    public override long Seek(long offset, SeekOrigin origin)
    {
        throw new NotSupportedException();
    }

    public override void SetLength(long value)
    {
        throw new NotSupportedException();
    }

    protected override void Dispose(bool disposing)
    {
        _outgoing.Complete();
        _incoming.Complete();
        base.Dispose(disposing);
    }
}
