using ConsoleRoguelike.GameRules.States;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using System.IO.Compression;
using System.Text;

namespace ConsoleRoguelike.Multiplayer.Serialization;

/// <summary>
/// Turns captured worlds (full snapshots and save games) and game messages into JSON and back.
/// <list type="bullet">
/// <item>Worlds keep the <see cref="Guid"/>s of their maps and entities, so they can be restored anywhere. They can also be GZip-compressed.</item>
/// <item>Actions and events are captured as value objects by the same convention as any state (<see cref="StateValues"/>),
/// with their entities and maps as network ids, and restored by resolving those ids.</item>
/// </list>
/// </summary>
public class StateJsonSerializer
{
    private readonly GameTypeNames _typeNames;
    private readonly JsonSerializer _worldSerializer;

    public StateJsonSerializer(GameTypeNames typeNames)
    {
        _typeNames = typeNames ?? throw new ArgumentNullException(nameof(typeNames));
        _worldSerializer = CreateSerializer(null);
    }

    public string SerializeWorld(WorldState state)
    {
        return Serialize(_worldSerializer, state);
    }

    public WorldState DeserializeWorld(string json)
    {
        return Deserialize<WorldState>(_worldSerializer, json);
    }

    public byte[] SerializeWorldCompressed(WorldState state)
    {
        using MemoryStream output = new MemoryStream();
        using (GZipStream gzip = new GZipStream(output, CompressionLevel.Optimal))
        {
            byte[] json = Encoding.UTF8.GetBytes(SerializeWorld(state));
            gzip.Write(json, 0, json.Length);
        }
        return output.ToArray();
    }

    public WorldState DeserializeWorldCompressed(byte[] compressed)
    {
        using GZipStream gzip = new GZipStream(new MemoryStream(compressed), CompressionMode.Decompress);
        using StreamReader reader = new StreamReader(gzip, Encoding.UTF8);
        return DeserializeWorld(reader.ReadToEnd());
    }

    /// <summary>
    /// Any captured data as JSON whose object keys are sorted at every level, so the same data always gives the same text
    /// whatever order it was built in. Used to hash it.
    /// </summary>
    public string SerializeCanonical(object value)
    {
        using StringWriter output = new StringWriter();
        WriteCanonical(output, value);
        return output.ToString();
    }

    internal void WriteCanonical(TextWriter output, object value)
    {
        using JsonTextWriter writer = new JsonTextWriter(output) { CloseOutput = false };
        WriteSorted(writer, JToken.FromObject(value, _worldSerializer));
    }

    private static void WriteSorted(JsonWriter writer, JToken token)
    {
        switch (token)
        {
            case JObject json:
                writer.WriteStartObject();
                foreach (JProperty property in json.Properties().OrderBy(x => x.Name, StringComparer.Ordinal))
                {
                    writer.WritePropertyName(property.Name);
                    WriteSorted(writer, property.Value);
                }
                writer.WriteEndObject();
                break;
            case JArray array:
                writer.WriteStartArray();
                foreach (JToken element in array)
                {
                    WriteSorted(writer, element);
                }
                writer.WriteEndArray();
                break;
            default:
                token.WriteTo(writer);
                break;
        }
    }

    /// <summary>
    /// An action or event, with every entity and map it refers to as its network id.
    /// </summary>
    public string SerializeMessage(object message, NetworkIds networkIds)
    {
        return Serialize(CreateSerializer(networkIds ?? throw new ArgumentNullException(nameof(networkIds))), StateValues.Capture(message));
    }

    /// <summary>
    /// An action or event created again, with the entities and maps of the network ids it refers to.
    /// </summary>
    public T DeserializeMessage<T>(string json, NetworkIds networkIds, StateResolver resolver)
    {
        object captured = Deserialize<object>(CreateSerializer(networkIds ?? throw new ArgumentNullException(nameof(networkIds))), json);
        return (T)StateValues.Restore(captured, typeof(T), resolver);
    }

    private JsonSerializer CreateSerializer(NetworkIds networkIds)
    {
        JsonSerializer serializer = new JsonSerializer
        {
            Formatting = Formatting.None,
            TypeNameHandling = TypeNameHandling.None,
            FloatParseHandling = FloatParseHandling.Double,
            DateParseHandling = DateParseHandling.None,
        };
        serializer.Converters.Add(new CapturedValueJsonConverter(_typeNames, networkIds));
        serializer.Converters.Add(new StringEnumConverter());
        return serializer;
    }

    private static string Serialize(JsonSerializer serializer, object value)
    {
        using StringWriter writer = new StringWriter();
        serializer.Serialize(writer, value);
        return writer.ToString();
    }

    private static T Deserialize<T>(JsonSerializer serializer, string json)
    {
        using JsonTextReader reader = new JsonTextReader(new StringReader(json));
        return serializer.Deserialize<T>(reader);
    }
}
