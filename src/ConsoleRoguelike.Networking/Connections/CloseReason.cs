namespace ConsoleRoguelike.Networking.Connections;

public enum CloseReason
{
    /// <summary>This side closed it.</summary>
    ClosedLocally,

    /// <summary>The other side closed it with a <see cref="Messages.Disconnect"/>.</summary>
    ClosedByPeer,

    /// <summary>The stream ended or failed without a <see cref="Messages.Disconnect"/>.</summary>
    ConnectionLost,

    /// <summary>Nothing arrived from the other side for longer than the timeout.</summary>
    TimedOut,

    /// <summary>The other side broke the protocol.</summary>
    ProtocolError,
}
