using ConsoleRoguelike.GameRules.Characters.Attributes;

namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Attributes;

public class CharacterAttributeIdentityProvider
{
    private readonly Dictionary<CharacterAttribute, CharacterAttributeIdentity> _identities;

    public CharacterAttributeIdentityProvider(Dictionary<CharacterAttribute, CharacterAttributeIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));
    }

    public CharacterAttributeIdentity Get(CharacterAttribute attribute)
    {
        return _identities[attribute];
    }
}