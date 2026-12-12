namespace ConsoleRoguelike.Networking.Messages;

/// <summary>
/// Turns messages into bytes and back. Invalid bytes throw a <see cref="ProtocolException"/>.
/// </summary>
public interface MessageSerializer
{
    byte[] Serialize(object message);
    object Deserialize(byte[] data);
}
