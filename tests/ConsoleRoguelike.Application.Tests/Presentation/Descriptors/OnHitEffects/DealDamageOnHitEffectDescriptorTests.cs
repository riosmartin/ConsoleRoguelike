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

        string description = new DealDamageOnHitEffectDescriptor("Deal {Damage} {DamageType} damage").GetDescription(_hero, effect);

        Assert.Equal($"Deal 7 {GameIdentities.Instance.DamageTypeIdentityProvider.Get(damageType).Name} damage", description);
    }

    [Fact]
    public void GetDescription_TokensAreCaseInsensitive()
    {
        DealDamageOnHitEffect effect = new DealDamageOnHitEffect(DamageType.Physical, 3);

        string description = new DealDamageOnHitEffectDescriptor("{damage}/{damageType}").GetDescription(_hero, effect);

        Assert.Equal($"3/{GameIdentities.Instance.DamageTypeIdentityProvider.Get(DamageType.Physical).Name}", description);
    }
}
