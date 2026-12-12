using ConsoleRoguelike.GameRules.Characters.Factions;

namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Factions;

public class FactionIdentityProvider
{
    private readonly Dictionary<CharacterFaction, FactionIdentity> _identities;

    public FactionIdentityProvider(Dictionary<CharacterFaction, FactionIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));

        if (identities.Count < Enum.GetValues(typeof(CharacterFaction)).Length)
            throw new ArgumentException($"Tried initializing {_identities.Count} Faction identities when there should be {Enum.GetValues(typeof(CharacterFaction)).Length}");
    }

    public FactionIdentity Get(CharacterFaction faction)
    {
        return _identities[faction];
    }
}
