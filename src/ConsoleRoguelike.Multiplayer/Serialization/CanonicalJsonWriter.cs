using ConsoleRoguelike.GameRules.States;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Serialization;
using System.Collections;
using System.Collections.Concurrent;

namespace ConsoleRoguelike.Multiplayer.Serialization;

/// <summary>
/// Writes captured data as canonical JSON (the keys of every object sorted) while walking it, without building a JSON tree
/// to sort. The text is the one the serializer gives with its keys sorted:
/// <list type="bullet">
/// <item>Captured values (<see cref="StateValues"/>) are written as <see cref="CapturedValueJsonConverter"/> does.</item>
/// <item>Records and other objects have the properties of the serializer's contract, which are sorted once per type.</item>
/// <item>Anything else is turned into a JSON tree and sorted.</item>
/// </list>
/// </summary>
internal class CanonicalJsonWriter
{
    private readonly GameTypeNames _typeNames;
    private readonly JsonSerializer _serializer;
    private readonly StringEnumConverter _enumConverter = new StringEnumConverter();
    private readonly ConcurrentDictionary<Type, JsonProperty[]> _sortedProperties = new ConcurrentDictionary<Type, JsonProperty[]>();
    //The JSON the converter gives each enum value, which it finds by reflection every time.
    private readonly ConcurrentDictionary<Enum, string> _enums = new ConcurrentDictionary<Enum, string>();

    public CanonicalJsonWriter(GameTypeNames typeNames, JsonSerializer serializer)
    {
        _typeNames = typeNames ?? throw new ArgumentNullException(nameof(typeNames));
        _serializer = serializer ?? throw new ArgumentNullException(nameof(serializer));
    }

    public void Write(JsonWriter writer, object value)
    {
        switch (value)
        {
            case null:
                writer.WriteNull();
                break;
            case string text:
                writer.WriteValue(text);
                break;
            case bool boolean:
                writer.WriteValue(boolean);
                break;
            case int number:
                writer.WriteValue(number);
                break;
            case long number:
                writer.WriteValue(number);
                break;
            case float number:
                writer.WriteValue(number);
                break;
            case double number:
                writer.WriteValue(number);
                break;
            case Guid id:
                writer.WriteValue(id);
                break;
            case Enum enumValue:
                writer.WriteRawValue(_enums.GetOrAdd(enumValue, WriteEnum));
                break;
            //Before the lists, as it is written as base64.
            case byte[] bytes:
                writer.WriteValue(bytes);
                break;
            case EntityReference reference:
                WriteReference(writer, CapturedValueJsonConverter.EntityKey, reference.Id);
                break;
            case MapReference reference:
                WriteReference(writer, CapturedValueJsonConverter.MapKey, reference.Id);
                break;
            case ValueState state:
                writer.WriteStartObject();
                //It sorts first: '$' goes before any character a parameter's name can have.
                WritePropertyName(writer, CapturedValueJsonConverter.TypeKey);
                writer.WriteValue(_typeNames.Shorten(state.Type));
                WriteSortedEntries(writer, state.Arguments);
                writer.WriteEndObject();
                break;
            case Point point:
                writer.WriteStartArray();
                writer.WriteValue(point.X);
                writer.WriteValue(point.Y);
                writer.WriteEndArray();
                break;
            case Dictionary<string, object> dictionary:
                writer.WriteStartObject();
                WriteSortedEntries(writer, dictionary);
                writer.WriteEndObject();
                break;
            default:
                WriteByContract(writer, value);
                break;
        }
    }

    private void WriteByContract(JsonWriter writer, object value)
    {
        switch (_serializer.ContractResolver.ResolveContract(value.GetType()))
        {
            //A declared nullable point isn't matched by the converter, so only the serializer knows how it is written.
            case JsonArrayContract array when array.CollectionItemType == typeof(Point?):
            case JsonObjectContract json when json.Properties.Any(x => x.PropertyType == typeof(Point?)):
                WriteSortedTree(writer, JToken.FromObject(value, _serializer));
                break;
            case JsonArrayContract { IsMultidimensionalArray: false }:
                writer.WriteStartArray();
                foreach (object element in (IEnumerable)value)
                {
                    Write(writer, element);
                }
                writer.WriteEndArray();
                break;
            case JsonObjectContract contract:
                writer.WriteStartObject();
                foreach (JsonProperty property in _sortedProperties.GetOrAdd(contract.UnderlyingType, _ => SortProperties(contract)))
                {
                    WritePropertyName(writer, property.PropertyName);
                    Write(writer, property.ValueProvider.GetValue(value));
                }
                writer.WriteEndObject();
                break;
            default:
                WriteSortedTree(writer, JToken.FromObject(value, _serializer));
                break;
        }
    }

    private void WriteSortedEntries(JsonWriter writer, Dictionary<string, object> dictionary)
    {
        string[] keys = new string[dictionary.Count];
        dictionary.Keys.CopyTo(keys, 0);
        Array.Sort(keys, StringComparer.Ordinal);
        foreach (string key in keys)
        {
            WritePropertyName(writer, key);
            Write(writer, dictionary[key]);
        }
    }

    private string WriteEnum(Enum value)
    {
        using StringWriter text = new StringWriter();
        using (JsonTextWriter writer = new JsonTextWriter(text))
        {
            _enumConverter.WriteJson(writer, value, _serializer);
        }
        return text.ToString();
    }

    //A name the writer wouldn't change by escaping it is written as it is: escaping looks at it character by character.
    private static void WritePropertyName(JsonWriter writer, string name)
    {
        if (writer is JsonTextWriter textWriter && !NeedsEscaping(name))
            textWriter.WritePropertyName(name, false);
        else
            writer.WritePropertyName(name);
    }

    //The characters the writer escapes by default between double quotes.
    private static bool NeedsEscaping(string text)
    {
        foreach (char character in text)
        {
            if (character < ' ' || character is '"' or '\\' or '\u0085' or '\u2028' or '\u2029')
                return true;
        }
        return false;
    }

    private static void WriteReference(JsonWriter writer, string key, Guid id)
    {
        writer.WriteStartObject();
        WritePropertyName(writer, key);
        writer.WriteValue(id);
        writer.WriteEndObject();
    }

    private static JsonProperty[] SortProperties(JsonObjectContract contract)
    {
        return contract.Properties.Where(x => x.Readable && !x.Ignored).OrderBy(x => x.PropertyName, StringComparer.Ordinal).ToArray();
    }

    private static void WriteSortedTree(JsonWriter writer, JToken token)
    {
        switch (token)
        {
            case JObject json:
                writer.WriteStartObject();
                foreach (JProperty property in json.Properties().OrderBy(x => x.Name, StringComparer.Ordinal))
                {
                    writer.WritePropertyName(property.Name);
                    WriteSortedTree(writer, property.Value);
                }
                writer.WriteEndObject();
                break;
            case JArray array:
                writer.WriteStartArray();
                foreach (JToken element in array)
                {
                    WriteSortedTree(writer, element);
                }
                writer.WriteEndArray();
                break;
            default:
                token.WriteTo(writer);
                break;
        }
    }
}
