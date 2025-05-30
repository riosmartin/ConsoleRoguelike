using ConsoleRoguelike.GameRules.Combat;

namespace ConsoleRoguelike.Application.Presentation.Identities.Combat;

public class ResistanceIdentityProvider
{
    private readonly Dictionary<Resistance, ResistanceIdentity> _identities;

    public ResistanceIdentityProvider(Dictionary<Resistance, ResistanceIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));

        if (identities.Count < Enum.GetValues(typeof(Resistance)).Length)
            throw new ArgumentException($"Tried initializing {_identities.Count} Resistance identities when there should be {Enum.GetValues(typeof(Resistance)).Length}");
    }

    public ResistanceIdentity Get(Resistance damageType)
    {
        return _identities[damageType];
    }
}