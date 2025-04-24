using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Stats;

public class StatIdentityProvider
{
    private readonly Dictionary<CharacterStat, StatIdentity> _identities;

    public StatIdentityProvider(Dictionary<CharacterStat, StatIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));

        if (identities.Count < Enum.GetValues(typeof(CharacterStat)).Length)
            throw new ArgumentException($"Tried initializing {_identities.Count} Stat identities when there should be {Enum.GetValues(typeof(CharacterStat)).Length}");
    }

    public StatIdentity Get(CharacterStat stat)
    {
        return _identities[stat];
    }
}