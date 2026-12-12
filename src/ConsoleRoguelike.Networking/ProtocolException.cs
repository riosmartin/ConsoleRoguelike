namespace ConsoleRoguelike.Networking;

/// <summary>
/// The other side broke the protocol: a frame too large, malformed JSON, an unknown message type, an unexpected message...
/// The connection is closed.
/// </summary>
public class ProtocolException : Exception
{
    public ProtocolException(string message) : base(message)
    {

    }

    public ProtocolException(string message, Exception innerException) : base(message, innerException)
    {

    }
}
