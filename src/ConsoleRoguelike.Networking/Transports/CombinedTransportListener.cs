using System.Threading.Channels;

namespace ConsoleRoguelike.Networking.Transports;

/// <summary>
/// Accepts the connections of every listener it combines, in the order they arrive.
/// </summary>
public class CombinedTransportListener : TransportListener
{
    private readonly Channel<TransportConnection> _accepted = Channel.CreateUnbounded<TransportConnection>();
    private readonly CancellationTokenSource _cancellation = new CancellationTokenSource();

    /// <summary>
    /// The listeners it combines, in the order of their transports.
    /// </summary>
    public IReadOnlyList<TransportListener> Listeners { get; }

    public CombinedTransportListener(List<TransportListener> listeners)
    {
        Listeners = listeners;
        foreach (TransportListener listener in listeners)
        {
            _ = Task.Run(() => AcceptFromAsync(listener));
        }
    }

    public async Task<TransportConnection> AcceptAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await _accepted.Reader.ReadAsync(cancellationToken);
        }
        catch (ChannelClosedException exception)
        {
            throw new ObjectDisposedException(nameof(CombinedTransportListener), exception);
        }
    }

    public void Dispose()
    {
        _cancellation.Cancel();
        foreach (TransportListener listener in Listeners)
        {
            listener.Dispose();
        }
        _accepted.Writer.TryComplete();
    }

    private async Task AcceptFromAsync(TransportListener listener)
    {
        while (!_cancellation.IsCancellationRequested)
        {
            try
            {
                _accepted.Writer.TryWrite(await listener.AcceptAsync(_cancellation.Token));
            }
            catch (Exception) when (_cancellation.IsCancellationRequested)
            {
                return;
            }
            catch (ObjectDisposedException)
            {
                return;
            }
            catch (Exception)
            {
                //A failed accept doesn't stop the others.
            }
        }
    }
}
