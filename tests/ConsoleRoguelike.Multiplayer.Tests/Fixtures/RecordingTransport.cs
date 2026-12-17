using ConsoleRoguelike.Networking.Transports;
using Newtonsoft.Json.Linq;
using System.Buffers.Binary;
using System.Text;

namespace ConsoleRoguelike.Multiplayer.Tests.Fixtures;

/// <summary>
/// Wraps a transport and records every message the server writes: its type and its size on the wire, frame header included.
/// It can also make the last client stop reading.
/// </summary>
public class RecordingTransport : Transport
{
    private readonly Transport _inner;
    private readonly List<(string Type, int Size)> _sent = new List<(string, int)>();
    private RecordingStream _lastConnection;

    public RecordingTransport(Transport inner)
    {
        _inner = inner;
    }

    public IReadOnlyList<(string Type, int Size)> Sent
    {
        get { lock (_sent) return _sent.ToList(); }
    }

    public TransportListener Listen()
    {
        return new RecordingListener(_inner.Listen(), this);
    }

    public Task<Stream> ConnectAsync(CancellationToken cancellationToken = default)
    {
        return _inner.ConnectAsync(cancellationToken);
    }

    /// <summary>
    /// From now on what the server writes to the last client that connected is never read: the writes don't finish.
    /// </summary>
    public void StallLastConnection()
    {
        _lastConnection.Stall();
    }

    private void Record(ReadOnlyMemory<byte> frame)
    {
        int length = BinaryPrimitives.ReadInt32LittleEndian(frame.Span);
        string type = JObject.Parse(Encoding.UTF8.GetString(frame.Span.Slice(4, length))).Value<string>("type");
        lock (_sent)
        {
            _sent.Add((type, frame.Length));
        }
    }

    private class RecordingListener : TransportListener
    {
        private readonly TransportListener _inner;
        private readonly RecordingTransport _transport;

        public RecordingListener(TransportListener inner, RecordingTransport transport)
        {
            _inner = inner;
            _transport = transport;
        }

        public async Task<TransportConnection> AcceptAsync(CancellationToken cancellationToken = default)
        {
            TransportConnection connection = await _inner.AcceptAsync(cancellationToken);
            RecordingStream stream = new RecordingStream(connection.Stream, _transport);
            _transport._lastConnection = stream;
            return connection with { Stream = stream };
        }

        public void Dispose()
        {
            _inner.Dispose();
        }
    }

    /// <summary>
    /// Every frame is written in a single write, so each write is one message.
    /// </summary>
    private class RecordingStream : Stream
    {
        private readonly Stream _inner;
        private readonly RecordingTransport _transport;
        private volatile bool _stalled;

        public void Stall()
        {
            _stalled = true;
        }

        public RecordingStream(Stream inner, RecordingTransport transport)
        {
            _inner = inner;
            _transport = transport;
        }

        public override bool CanRead => true;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override long Length => throw new NotSupportedException();
        public override long Position { get => throw new NotSupportedException(); set => throw new NotSupportedException(); }

        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default) => _inner.ReadAsync(buffer, cancellationToken);

        public override async ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default)
        {
            if (_stalled)
                await Task.Delay(Timeout.Infinite, cancellationToken);

            _transport.Record(buffer);
            await _inner.WriteAsync(buffer, cancellationToken);
        }

        public override Task FlushAsync(CancellationToken cancellationToken) => _inner.FlushAsync(cancellationToken);
        public override void Flush() => _inner.Flush();
        public override int Read(byte[] buffer, int offset, int count) => _inner.Read(buffer, offset, count);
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
