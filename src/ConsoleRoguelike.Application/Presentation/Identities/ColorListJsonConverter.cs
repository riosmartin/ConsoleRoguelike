using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities;

/// <summary>
/// Reads a list of colours, each one written like <see cref="ColorJsonConverter"/> reads them.
/// </summary>
public class ColorListJsonConverter : JsonConverter
{
    private readonly ColorJsonConverter _colorConverter = new ColorJsonConverter();

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        throw new NotImplementedException("Not implemented yet");
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null)
            throw new Exception("Null token detected when parsing a color list");

        JArray array = JArray.Load(reader);
        var colors = new List<Color>();
        foreach (JToken token in array)
        {
            using JsonReader colorReader = token.CreateReader();
            colorReader.Read();
            colors.Add((Color)_colorConverter.ReadJson(colorReader, typeof(Color), null, serializer));
        }
        return colors;
    }

    public override bool CanWrite
    {
        get { return false; }
    }

    public override bool CanConvert(Type objectType)
    {
        return false;
    }
}
