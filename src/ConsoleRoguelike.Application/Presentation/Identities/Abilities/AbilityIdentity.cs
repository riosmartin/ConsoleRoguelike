using ConsoleRoguelike.Application.Presentation.Descriptors;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Abilities;

public class AbilityIdentity
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    [JsonConverter(typeof(DescriptorJsonConverter))]
    public Descriptor CastDescriptor { get; set; }

    public AbilityIdentity(string name, string description, Descriptor castDescriptor)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        CastDescriptor = castDescriptor ?? throw new ArgumentNullException(nameof(castDescriptor));
    }
}