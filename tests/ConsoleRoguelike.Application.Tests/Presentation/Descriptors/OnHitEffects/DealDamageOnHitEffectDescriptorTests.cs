using ConsoleRoguelike.Application.Presentation.Descriptors.OnHitEffects;
using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Combat.OnHitEffects;

namespace ConsoleRoguelike.Application.Tests.Presentation.Descriptors.OnHitEffects;

public class DealDamageOnHitEffectDescriptorTests
{
    private readonly Hero _hero = new Hero(Guid.NewGuid(), "Hero", 100, 100);

    [Theory]
    [InlineData(DamageType.Magical)]
    [InlineData(DamageType.Phantasmal)]
    [InlineData(DamageType.True)]
    public void GetDescription_ReplacesTheDamageAndTheDamageTypeName(DamageType damageType)
    {
        DealDamageOnHitEffect effect = new DealDamageOnHitEffect(damageType, 7);

        string description = new DealDamageOnHitEffectDescriptor("on-hit-effect-DealDamageOnHitEffect.effect").GetDescription(_hero, effect);

        Assert.Equal($"Deal 7 {GameIdentities.Instance.DamageTypeIdentityProvider.Get(damageType).Name} damage", description);
    }
}
