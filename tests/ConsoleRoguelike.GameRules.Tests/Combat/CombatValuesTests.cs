namespace ConsoleRoguelike.GameRules.Tests.Combat;

public class CombatValuesTests
{
    [Fact]
    public void Attack_Constructor_AssignsValues()
    {
        Character attacker = new TestCreature();
        List<OnHitEffect> onHitEffects = new List<OnHitEffect>();

        Attack attack = new Attack(attacker, AttackType.Ranged, DamageType.Magical, 12, 80, 15, onHitEffects);

        Assert.Same(attacker, attack.Attacker);
        Assert.Equal(AttackType.Ranged, attack.AttackType);
        Assert.Equal(DamageType.Magical, attack.DamageType);
        Assert.Equal(12, attack.Damage);
        Assert.Equal(80, attack.HitChance);
        Assert.Equal(15, attack.CritChance);
        Assert.Same(onHitEffects, attack.OnHitEffects);
    }

    [Fact]
    public void Attack_NullAttacker_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new Attack(null, AttackType.Melee, DamageType.Physical, 1, 100, 0, null));
    }

    [Fact]
    public void Attack_NullOnHitEffects_UsesAnEmptyList()
    {
        Attack attack = new Attack(new TestCreature(), AttackType.Melee, DamageType.Physical, 1, 100, 0, null);

        Assert.NotNull(attack.OnHitEffects);
        Assert.Empty(attack.OnHitEffects);
    }

    [Fact]
    public void AttackResult_DamageConstructor_IsAHit()
    {
        AttackResult result = new AttackResult(9);

        Assert.Equal(AttackResultType.Hit, result.Type);
        Assert.Equal(9, result.DamageDealt);
    }

    [Fact]
    public void AttackResult_FullConstructor_AssignsValues()
    {
        AttackResult result = new AttackResult(AttackResultType.Negated, 3);

        Assert.Equal(AttackResultType.Negated, result.Type);
        Assert.Equal(3, result.DamageDealt);
    }

    [Fact]
    public void AttackResult_Shortcuts_DealNoDamage()
    {
        Assert.Equal(new AttackResult(AttackResultType.Dodged, 0), AttackResult.Dodged);
        Assert.Equal(new AttackResult(AttackResultType.Blocked, 0), AttackResult.Blocked);
        Assert.Equal(new AttackResult(AttackResultType.Ignored, 0), AttackResult.Ignored);
    }

    [Theory]
    [InlineData(10, 2f, 20)]
    [InlineData(10, 1.55f, 15)]
    [InlineData(10, 0.5f, 5)]
    [InlineData(10, 0f, 0)]
    public void Healing_MultiplyHealing_ScalesAndTruncatesTheAmount(int amount, float factor, int expected)
    {
        Healing healing = new Healing(amount);

        healing.MultiplyHealing(factor);

        Assert.Equal(expected, healing.Amount);
    }

    [Fact]
    public void HealingResult_AssignsAppliedHealing()
    {
        Assert.Equal(4, new HealingResult(4).HealingApplied);
    }
}
