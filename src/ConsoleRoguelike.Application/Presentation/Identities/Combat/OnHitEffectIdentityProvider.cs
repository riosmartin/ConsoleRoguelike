using ConsoleRoguelike.GameRules.Combat.OnHitEffects;

namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Combat;

public class OnHitEffectIdentityProvider
{
    private readonly Dictionary<Type, OnHitEffectIdentity> _identities;

    public OnHitEffectIdentityProvider(Dictionary<Type, OnHitEffectIdentity> identities)
    {
        _identities = identities ?? throw new ArgumentNullException(nameof(identities));
    }

    public OnHitEffectIdentity Get(OnHitEffect onHitEffect)
    {
        return _identities[onHitEffect.GetType()];
    }
}