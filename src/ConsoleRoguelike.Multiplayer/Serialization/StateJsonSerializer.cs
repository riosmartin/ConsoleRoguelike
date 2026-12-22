using ConsoleRoguelike.GameRules.States;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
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
    private readonly CanonicalJsonWriter _canonicalWriter;

    public StateJsonSerializer(GameTypeNames typeNames)
    {
        _typeNames = typeNames ?? throw new ArgumentNullException(nameof(typeNames));
        _worldSerializer = CreateSerializer(null);
        _canonicalWriter = new CanonicalJsonWriter(_typeNames, _worldSerializer);
    }

    public string SerializeWorld(WorldState state)
    {
        return Serialize(_worldSerializer, state);
    }

    public WorldState DeserializeWorld(string json)
    {
        WorldState world = Deserialize<WorldState>(_worldSerializer, json);
        // The old staffs are now color focuses. Keep their ids, materials and enchantments.
        for (int i = 0; i < world.Entities.Count; i++)
        {
            EntityState entity = world.Entities[i];
            string name = entity.Type.Split('.').Last();
            string replacement = name switch
            {
                "Quarterstaff" => "GreenStaff",
                "GnarledStaff" => "BlueStaff",
                "GreatStaff" => "RedStaff",
                _ => null
            };
            if (replacement != null)
                world.Entities[i] = entity with { Type = entity.Type[..^name.Length] + replacement };
        }
        // Older worlds stored Wood as the material name or enum value zero.
        foreach (EntityState entity in world.Entities)
        {
            if (!entity.Values.TryGetValue("material", out object material) ||
                (material?.ToString() != "Wood" && material?.ToString() != "0"))
                continue;
            entity.Values["material"] = "Bronze";
            if (entity.Values.TryGetValue("baseValue", out object value))
                entity.Values["baseValue"] = (int)Math.Round(Convert.ToInt32(value) * 1.5);
        }
        return world;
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
        _canonicalWriter.Write(writer, value ?? throw new ArgumentNullException(nameof(value)));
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
