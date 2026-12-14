using ConsoleRoguelike.Application.Presentation.Descriptors;
using ConsoleRoguelike.Application.Presentation.Descriptors.Generic;
using ConsoleRoguelike.Application.Presentation.Identities;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Tests.Presentation.Identities;

public class JsonConvertersTests
{
    private class ColorHolder
    {
        [JsonConverter(typeof(ColorJsonConverter))]
        public Color Color { get; set; }
    }

    private class DescriptorHolder
    {
        [JsonConverter(typeof(DescriptorJsonConverter))]
        public Descriptor Descriptor { get; set; }
    }

    [Fact]
    public void ColorJsonConverter_ReadsAnRgbArray()
    {
        ColorHolder holder = JsonConvert.DeserializeObject<ColorHolder>("{ \"Color\": [10, 20, 30] }");

        Assert.Equal(new Color(10, 20, 30), holder.Color);
    }

    [Theory]
    [InlineData("[10, 20]")]
    [InlineData("[10, 20, 30, 40]")]
    public void ColorJsonConverter_WrongNumberOfChannels_Throws(string array)
    {
        Assert.Throws<Exception>(() => JsonConvert.DeserializeObject<ColorHolder>($"{{ \"Color\": {array} }}"));
    }

    [Fact]
    public void ColorJsonConverter_NullColor_Throws()
    {
        Assert.Throws<Exception>(() => JsonConvert.DeserializeObject<ColorHolder>("{ \"Color\": null }"));
    }

    [Fact]
    public void ColorJsonConverter_IsReadOnly()
    {
        ColorJsonConverter converter = new ColorJsonConverter();

        Assert.False(converter.CanWrite);
        Assert.False(converter.CanConvert(typeof(Color)));
        Assert.Throws<NotImplementedException>(() => converter.WriteJson(null, Color.White, null));
    }

    [Fact]
    public void DescriptorJsonConverter_CreatesTheNamedDescriptorWithItsTemplateKey()
    {
        DescriptorHolder holder = JsonConvert.DeserializeObject<DescriptorHolder>("{ \"Descriptor\": { \"Type\": \"GenericDescriptor\", \"TemplateKey\": \"Hello\" } }");

        Assert.IsType<GenericDescriptor>(holder.Descriptor);
    }

    [Fact]
    public void DescriptorJsonConverter_UnknownType_ThrowsJsonSerializationException()
    {
        Assert.Throws<JsonSerializationException>(() => JsonConvert.DeserializeObject<DescriptorHolder>("{ \"Descriptor\": { \"Type\": \"MissingDescriptor\", \"TemplateKey\": \"Hello\" } }"));
    }

    [Theory]
    [InlineData("{ \"Type\": \"\", \"TemplateKey\": \"Hello\" }")]
    [InlineData("{ \"Type\": \"GenericDescriptor\", \"TemplateKey\": \"\" }")]
    public void DescriptorJsonConverter_EmptyTypeOrTemplateKey_ThrowsJsonSerializationException(string descriptorJson)
    {
        Assert.Throws<JsonSerializationException>(() => JsonConvert.DeserializeObject<DescriptorHolder>($"{{ \"Descriptor\": {descriptorJson} }}"));
    }

    [Fact]
    public void DescriptorJsonConverter_IsReadOnly()
    {
        DescriptorJsonConverter converter = new DescriptorJsonConverter();

        Assert.False(converter.CanWrite);
        Assert.False(converter.CanConvert(typeof(Descriptor)));
    }

    [Fact]
    public void DescriptorJsonConverter_WriteJson_WritesATypeFullNameAndRejectsOtherValues()
    {
        DescriptorJsonConverter converter = new DescriptorJsonConverter();
        StringWriter text = new StringWriter();
        using JsonTextWriter writer = new JsonTextWriter(text);

        converter.WriteJson(writer, typeof(GenericDescriptor), new JsonSerializer());
        writer.Flush();

        Assert.Equal($"\"{typeof(GenericDescriptor).FullName}\"", text.ToString());
        Assert.Throws<JsonSerializationException>(() => converter.WriteJson(writer, "not a type", new JsonSerializer()));
    }
}
