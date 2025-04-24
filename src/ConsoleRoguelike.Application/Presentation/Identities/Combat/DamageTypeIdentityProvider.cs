using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat;

namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Combat;

public class DamageTypeIdentityProvider
{
    private readonly Dictionary<DamageType, DamageTypeIdentity> _identities;

    public DamageTypeIdentityProvider(Dictionary<DamageType, DamageTypeIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));

        if (identities.Count < Enum.GetValues(typeof(DamageType)).Length)
            throw new ArgumentException($"Tried initializing {_identities.Count} DamageType identities when there should be {Enum.GetValues(typeof(DamageType)).Length}");
    }

    public DamageTypeIdentity Get(DamageType damageType)
    {
        return _identities[damageType];
    }
}