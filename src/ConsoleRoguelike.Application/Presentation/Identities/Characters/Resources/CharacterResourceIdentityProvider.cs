using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;

public class CharacterResourceIdentityProvider
{
    private readonly Dictionary<CharacterResource, CharacterResourceIdentity> _identities;

    public CharacterResourceIdentityProvider(Dictionary<CharacterResource, CharacterResourceIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));
    }

    public CharacterResourceIdentity Get(CharacterResource resource)
    {
        return _identities[resource];
    }
}