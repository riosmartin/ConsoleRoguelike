using ConsoleRoguelike.Application.Presentation.Descriptors;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Abilities;

public class AbilityIdentity
{
    public string Name { get; private set; }
    public string Description { get; private set; }
    [JsonConverter(typeof(DescriptorJsonConverter))]
    public Descriptor<Ability> CastDescriptor { get; set; }

    public AbilityIdentity(string name, string description, Descriptor<Ability> castDescriptor)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Description = description ?? throw new ArgumentNullException(nameof(description));
        CastDescriptor = castDescriptor ?? throw new ArgumentNullException(nameof(castDescriptor));
    }
}