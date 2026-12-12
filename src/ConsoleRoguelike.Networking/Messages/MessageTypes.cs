namespace ConsoleRoguelike.Networking.Messages;

/// <summary>
/// The fixed table of message types: a message's type is looked up here by name, never created from whatever the sender says.
/// The protocol's own messages are always registered; the game registers its own.
/// </summary>
public class MessageTypes
{
    private readonly Dictionary<string, Type> _types = new Dictionary<string, Type>();
    private readonly Dictionary<Type, string> _names = new Dictionary<Type, string>();

    public MessageTypes()
    {
        Register<Hello>();
        Register<AwaitingApproval>();
        Register<Welcome>();
        Register<Rejected>();
        Register<Ping>();
        Register<Pong>();
        Register<Disconnect>();
    }

    /// <summary>
    /// Registers a message type, by its simple name unless another one is given.
    /// </summary>
    public MessageTypes Register<T>(string name = null)
    {
        name ??= typeof(T).Name;
        if (_types.ContainsKey(name))
            throw new ArgumentException($"A message type is already called {name}", nameof(name));
        if (_names.ContainsKey(typeof(T)))
            throw new ArgumentException($"{typeof(T).Name} is already registered");

        _types.Add(name, typeof(T));
        _names.Add(typeof(T), name);
        return this;
    }

    public string GetName(Type type)
    {
        return _names.TryGetValue(type, out string name) ? name : throw new ArgumentException($"{type.Name} isn't a registered message type", nameof(type));
    }

    public Type GetType(string name)
    {
        return name is not null && _types.TryGetValue(name, out Type type) ? type : throw new ProtocolException($"Unknown message type {name ?? "(none)"}");
    }
}
