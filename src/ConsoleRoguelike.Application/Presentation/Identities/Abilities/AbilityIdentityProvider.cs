using ConsoleRoguelike.GameRules.Characters.Abilities;

namespace ConsoleRoguelike.Application.Presentation.Identities.Abilities;

public class AbilityIdentityProvider
{
    private readonly Dictionary<Type, AbilityIdentity> _identities;

    public AbilityIdentityProvider(Dictionary<Type, AbilityIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));
    }

    public AbilityIdentity Get(Ability ability)
    {
        return _identities[ability.GetType()];
    }
}