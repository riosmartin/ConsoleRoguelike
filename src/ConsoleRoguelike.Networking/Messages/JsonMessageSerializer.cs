using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using System.Text;

namespace ConsoleRoguelike.Networking.Messages;

/// <summary>
/// Messages as UTF-8 JSON in an envelope: <c>{"type": "Welcome", "body": {...}}</c>. The type must be a registered one
/// (<see cref="MessageTypes"/>), and the sender can't choose any other .NET type: Newtonsoft's TypeNameHandling is never used.
/// The game can add the converters its own messages need.
/// </summary>
public class JsonMessageSerializer : MessageSerializer
{
    private const string TypeProperty = "type";
    private const string BodyProperty = "body";

    private readonly MessageTypes _types;
    private readonly JsonSerializer _serializer;

    public JsonMessageSerializer(MessageTypes types, params JsonConverter[] converters)
    {
        _types = types ?? throw new ArgumentNullException(nameof(types));
        _serializer = new JsonSerializer
        {
            Formatting = Formatting.None,
            TypeNameHandling = TypeNameHandling.None,
            MetadataPropertyHandling = MetadataPropertyHandling.Ignore,
            FloatParseHandling = FloatParseHandling.Double,
            DateParseHandling = DateParseHandling.None,
        };
        _serializer.Converters.Add(new StringEnumConverter());
        foreach (JsonConverter converter in converters)
        {
            _serializer.Converters.Add(converter);
        }
    }

    public byte[] Serialize(object message)
    {
        JObject envelope = new JObject
        {
            { TypeProperty, _types.GetName(message.GetType()) },
            { BodyProperty, JToken.FromObject(message, _serializer) },
        };
        return Encoding.UTF8.GetBytes(envelope.ToString(Formatting.None));
    }

    public object Deserialize(byte[] data)
    {
        JObject envelope;
        try
        {
            envelope = JObject.Parse(Encoding.UTF8.GetString(data));
        }
        catch (JsonException exception)
        {
            throw new ProtocolException("A message isn't valid JSON", exception);
        }

        Type type = _types.GetType(envelope.Value<string>(TypeProperty));
        JToken body = envelope[BodyProperty] ?? throw new ProtocolException($"A {type.Name} message has no body");
        try
        {
            return body.ToObject(type, _serializer) ?? throw new ProtocolException($"A {type.Name} message has an empty body");
        }
        catch (JsonException exception)
        {
            throw new ProtocolException($"A {type.Name} message has an invalid body", exception);
        }
    }
}
