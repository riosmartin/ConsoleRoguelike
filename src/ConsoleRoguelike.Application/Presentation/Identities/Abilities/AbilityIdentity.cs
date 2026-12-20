using ConsoleRoguelike.Application.Presentation.Descriptors;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Abilities;

public class AbilityIdentity
{
    private readonly string _nameKey;
    private readonly string _descriptionKey;

    public string Name => GameTexts.Instance.Get(_nameKey);
    public string Description => GameTexts.Instance.Get(_descriptionKey);
    public int? Glyph { get; set; }
    [JsonConverter(typeof(ColorJsonConverter))]
    public Color GlyphColor { get; set; }
    [JsonConverter(typeof(DescriptorJsonConverter))]
    public Descriptor CastDescriptor { get; set; }

    public AbilityIdentity(string nameKey, string descriptionKey, Descriptor castDescriptor)
    {
        _nameKey = nameKey ?? throw new ArgumentNullException(nameof(nameKey));
        _descriptionKey = descriptionKey ?? throw new ArgumentNullException(nameof(descriptionKey));
        CastDescriptor = castDescriptor ?? throw new ArgumentNullException(nameof(castDescriptor));
    }
}