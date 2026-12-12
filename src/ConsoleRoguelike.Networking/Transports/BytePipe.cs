namespace ConsoleRoguelike.Networking.Transports;

/// <summary>
/// Bytes written by one side and read by the other, in order. Reading waits until there are bytes, and returns 0 once
/// the pipe is completed and every byte has been read.
/// </summary>
public class BytePipe
{
    private readonly object _lock = new object();
    private readonly Queue<byte[]> _chunks = new Queue<byte[]>();
    private int _offset;
    private bool _completed;
    private TaskCompletionSource _waiter;

    public void Write(ReadOnlySpan<byte> bytes)
    {
        TaskCompletionSource waiter;
        lock (_lock)
        {
            if (_completed)
                throw new IOException("The pipe is closed");

            if (bytes.IsEmpty)
                return;

            _chunks.Enqueue(bytes.ToArray());
            waiter = TakeWaiter();
        }
        waiter?.TrySetResult();
    }

    public async ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken)
    {
        while (true)
        {
            Task wait;
            lock (_lock)
            {
                if (_chunks.Any())
                    return ReadChunks(buffer.Span);

                if (_completed)
                    return 0;

                _waiter ??= new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
                wait = _waiter.Task;
            }

            await wait.WaitAsync(cancellationToken);
        }
    }

    public void Complete()
    {
        TaskCompletionSource waiter;
        lock (_lock)
        {
            _completed = true;
            waiter = TakeWaiter();
        }
        waiter?.TrySetResult();
    }

    private int ReadChunks(Span<byte> buffer)
    {
        int read = 0;
        while (read < buffer.Length && _chunks.Any())
        {
            byte[] chunk = _chunks.Peek();
            int count = Math.Min(buffer.Length - read, chunk.Length - _offset);
            chunk.AsSpan(_offset, count).CopyTo(buffer[read..]);
            read += count;
            _offset += count;
            if (_offset == chunk.Length)
            {
                _chunks.Dequeue();
                _offset = 0;
            }
        }
        return read;
    }

    private TaskCompletionSource TakeWaiter()
    {
        TaskCompletionSource waiter = _waiter;
        _waiter = null;
        return waiter;
    }
}
