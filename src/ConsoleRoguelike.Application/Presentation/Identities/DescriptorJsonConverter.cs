using Newtonsoft.Json;
using System.Reflection;

namespace ConsoleRoguelike.Application.Presentation.Identities;

public class DescriptorJsonConverter : JsonConverter
{
    public override object ReadJson(JsonReader reader, Type objectType, object existingValue, JsonSerializer serializer)
    {
        Dictionary<string, string> fields = serializer.Deserialize<Dictionary<string, string>>(reader);
        string typeName = fields["Type"];
        string template = fields["Template"];

        if (string.IsNullOrEmpty(fields["Type"]))
            throw new JsonSerializationException("Type name is empty or null.");

        if (string.IsNullOrEmpty(fields["Template"]))
            throw new JsonSerializationException("Template is empty or null.");

        Assembly assembly = AppDomain.CurrentDomain.GetAssemblies().Single(assembly => assembly.GetName().Name.Contains("ConsoleRoguelike.Application"));

        try
        {
            Type type = assembly.GetTypes().SingleOrDefault(x => x.Name == typeName);

            if (type == null)
                throw new JsonSerializationException($"Type '{typeName}' not found in assembly '{assembly.GetName()}'.");

            return Activator.CreateInstance(type, template);
        }
        catch (Exception ex)
        {
            throw new JsonSerializationException($"Error loading type from assembly '{assembly.GetName()}': {ex.Message}", ex);
        }
    }

    public override void WriteJson(JsonWriter writer, object value, JsonSerializer serializer)
    {
        if (value is Type type)
        {
            writer.WriteValue(type.FullName);
        }
        else
        {
            throw new JsonSerializationException("Expected type object value.");
        }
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