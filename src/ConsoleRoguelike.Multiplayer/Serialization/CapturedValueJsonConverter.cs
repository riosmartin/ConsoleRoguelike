using ConsoleRoguelike.GameRules.States;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Globalization;

namespace ConsoleRoguelike.Multiplayer.Serialization;

/// <summary>
/// Writes captured values (<see cref="StateValues"/>) as compact JSON, and reads them back as the loose values
/// <see cref="StateValues.Restore"/> accepts:
/// <list type="bullet">
/// <item>Entity references as <c>{"$e": id}</c> and map references as <c>{"$m": id}</c>, with network ids when there are some, or Guids otherwise.</item>
/// <item>Value objects as <c>{"$t": "TypeName", "argument": value...}</c>.</item>
/// <item>Points as <c>[x, y]</c>.</item>
/// <item>Anything else as plain JSON: numbers, strings (enums by name), lists and objects.</item>
/// </list>
/// </summary>
public class CapturedValueJsonConverter : JsonConverter
{
    internal const string EntityKey = "$e";
    internal const string MapKey = "$m";
    internal const string TypeKey = "$t";

    private readonly GameTypeNames _typeNames;
    private readonly NetworkIds _networkIds;

    public CapturedValueJsonConverter(GameTypeNames typeNames, NetworkIds networkIds = null)
    {
        _typeNames = typeNames ?? throw new ArgumentNullException(nameof(typeNames));
        _networkIds = networkIds;
    }

    public override bool CanConvert(Type objectType)
    {
        return objectType == typeof(object) || objectType == typeof(EntityReference) || objectType == typeof(MapReference)
               || objectType == typeof(ValueState) || objectType == typeof(Point);
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        switch (value)
        {
            case EntityReference reference:
                WriteReference(writer, EntityKey, reference.Id);
                break;
            case MapReference reference:
                WriteReference(writer, MapKey, reference.Id);
                break;
            case ValueState state:
                writer.WriteStartObject();
                writer.WritePropertyName(TypeKey);
                writer.WriteValue(_typeNames.Shorten(state.Type));
                foreach (KeyValuePair<string, object> argument in state.Arguments)
                {
                    writer.WritePropertyName(argument.Key);
                    serializer.Serialize(writer, argument.Value);
                }
                writer.WriteEndObject();
                break;
            case Point point:
                writer.WriteStartArray();
                writer.WriteValue(point.X);
                writer.WriteValue(point.Y);
                writer.WriteEndArray();
                break;
            default:
                throw new JsonSerializationException($"{value.GetType().Name} isn't a captured value");
        }
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        JToken token = JToken.Load(reader);
        if (objectType == typeof(Point))
            return new Point(token[0].Value<int>(), token[1].Value<int>());

        return ReadLoose(token);
    }

    private void WriteReference(JsonWriter writer, string key, Guid id)
    {
        writer.WriteStartObject();
        writer.WritePropertyName(key);
        if (_networkIds is null)
            writer.WriteValue(id);
        else
            writer.WriteValue(_networkIds.GetId(id));
        writer.WriteEndObject();
    }

    private Guid ReadId(JToken token)
    {
        return _networkIds is null ? Guid.Parse(token.Value<string>()) : _networkIds.GetGuid(token.Value<int>());
    }

    private object ReadLoose(JToken token)
    {
        switch (token)
        {
            case JObject json when json.ContainsKey(EntityKey):
                return new EntityReference(ReadId(json[EntityKey]));
            case JObject json when json.ContainsKey(MapKey):
                return new MapReference(ReadId(json[MapKey]));
            case JObject json when json.ContainsKey(TypeKey):
                return new ValueState(_typeNames.Expand(json[TypeKey].Value<string>()),
                                      json.Properties().Where(x => x.Name != TypeKey).ToDictionary(x => x.Name, x => ReadLoose(x.Value)));
            case JObject json:
                return json.Properties().ToDictionary(x => x.Name, x => ReadLoose(x.Value));
            case JArray array:
                return array.Select(ReadLoose).ToList();
            case JValue value:
                return value.Type switch
                {
                    JTokenType.Integer => Convert.ToInt64(value.Value, CultureInfo.InvariantCulture),
                    JTokenType.Float => Convert.ToDouble(value.Value, CultureInfo.InvariantCulture),
                    JTokenType.Guid or JTokenType.Date => value.ToString(CultureInfo.InvariantCulture),
                    _ => value.Value,
                };
            default:
                throw new JsonSerializationException($"Unexpected JSON {token.Type}");
        }
    }
}
