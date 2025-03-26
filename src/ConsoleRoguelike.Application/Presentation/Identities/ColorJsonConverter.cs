using Newtonsoft.Json.Linq;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities;

public class ColorJsonConverter : JsonConverter
{

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        throw new NotImplementedException("Not implemented yet");
    }

    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        if (reader.TokenType == JsonToken.Null)
            throw new Exception("Null token detected when parsing color");

        JArray array = JArray.Load(reader);
        if (array.Count != 3)
            throw new Exception("Tried to parse a color with more or less than 3 parameters");

        return new Color((int)array[0], (int)array[1], (int)array[2]);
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