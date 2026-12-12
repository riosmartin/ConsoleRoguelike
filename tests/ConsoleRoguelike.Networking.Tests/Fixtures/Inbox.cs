using System.Threading.Channels;

namespace ConsoleRoguelike.Networking.Tests.Fixtures;

/// <summary>
/// Collects what events report, so a test can wait for the next one.
/// </summary>
public class Inbox<T>
{
    public static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    private readonly Channel<T> _items = Channel.CreateUnbounded<T>();
    private int _count;

    public int Count => Volatile.Read(ref _count);

    public void Add(T item)
    {
        Interlocked.Increment(ref _count);
        _items.Writer.TryWrite(item);
    }

    public async Task<T> NextAsync()
    {
        return await _items.Reader.ReadAsync().AsTask().WaitAsync(Timeout);
    }

    public bool TryNext(out T item)
    {
        return _items.Reader.TryRead(out item);
    }
}
