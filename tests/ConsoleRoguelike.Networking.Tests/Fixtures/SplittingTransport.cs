namespace ConsoleRoguelike.Networking.Tests.Fixtures;

/// <summary>
/// Wraps another transport so that writes and reads split into small pieces. A flush completes after a short delay,
/// so the receiver can handle a frame before the sender's write has completed.
/// </summary>
public class SplittingTransport : Transport
{
    private readonly Transport _inner;

    public SplittingTransport(Transport inner)
    {
        _inner = inner;
    }

    public TransportListener Listen()
    {
        return new SplittingListener(_inner.Listen());
    }

    public async Task<Stream> ConnectAsync(CancellationToken cancellationToken = default)
    {
        return new SplittingStream(await _inner.ConnectAsync(cancellationToken));
    }

    private class SplittingListener : TransportListener
    {
        private readonly TransportListener _inner;

        public SplittingListener(TransportListener inner)
        {
            _inner = inner;
        }

        public async Task<TransportConnection> AcceptAsync(CancellationToken cancellationToken = default)
        {
            TransportConnection connection = await _inner.AcceptAsync(cancellationToken);
            return connection with { Stream = new SplittingStream(connection.Stream) };
        }

        public void Dispose()
        {
            _inner.Dispose();
        }
    }

    private class SplittingStream : Stream
    {
        private readonly Stream _inner;
        private readonly Random _readRandom = new Random(7);
        private readonly Random _writeRandom = new Random(7);

        public SplittingStream(Stream inner)
        {
            _inner = inner;
        }

        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }

        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            return _inner.ReadAsync(buffer[..Math.Min(buffer.Length, _readRandom.Next(1, 4))], cancellationToken);
        }

        public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
        {
            int written = 0;
            while (written < buffer.Length)
            {
                int count = Math.Min(buffer.Length - written, _writeRandom.Next(1, 6));
                await _inner.WriteAsync(buffer.Slice(written, count), cancellationToken);
                await _inner.FlushAsync(cancellationToken);
                written += count;
                if (written < buffer.Length)
                    await Task.Yield();
            }
        }

        public override async Task FlushAsync(CancellationToken cancellationToken)
        {
            await _inner.FlushAsync(cancellationToken);
            await Task.Delay(1, cancellationToken);
        }
        public override void Flush() => _inner.Flush();
        public override int Read(byte[] buffer, int offset, int count) => ReadAsync(buffer.AsMemory(offset, count)).AsTask().GetAwaiter().GetResult();
        public override void Write(byte[] buffer, int offset, int count) => WriteAsync(buffer.AsMemory(offset, count)).AsTask().GetAwaiter().GetResult();
        public override long Seek(long offset, SeekOrigin origin) => throw new NotSupportedException();
        public override void SetLength(long value) => throw new NotSupportedException();

        protected override void Dispose(bool disposing)
        {
            _inner.Dispose();
            base.Dispose(disposing);
        }
    }
}
