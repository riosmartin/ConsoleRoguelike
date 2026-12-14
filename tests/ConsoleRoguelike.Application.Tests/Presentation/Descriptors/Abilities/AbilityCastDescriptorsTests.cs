using ConsoleRoguelike.Application.Presentation.Descriptors.Abilities;
using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Skills.Abilities.BlackMagic;
using ConsoleRoguelike.Demo.Skills.Abilities.BlueMagic;
using ConsoleRoguelike.Demo.Skills.Abilities.GreenMagic;
using ConsoleRoguelike.Demo.Skills.Abilities.RedMagic;

namespace ConsoleRoguelike.Application.Tests.Presentation.Descriptors.Abilities;

/// <summary>
/// The cast descriptors of the Demo abilities.
/// </summary>
public class AbilityCastDescriptorsTests
{
    private readonly Hero _hero = new Hero(Guid.NewGuid(), "Hero", 100, 100);

    public AbilityCastDescriptorsTests()
    {
        EventBag eventBag = new EventBag();
        _hero.AlterAttribute(CharacterAttribute.Intelligence, 4, eventBag);
        _hero.AlterBonusSkill(CharacterSkill.RedMagic, 10, eventBag);
        _hero.AlterBonusSkill(CharacterSkill.BlueMagic, 10, eventBag);
        _hero.AlterBonusSkill(CharacterSkill.BlackMagic, 10, eventBag);
    }

    [Fact]
    public void Spark_ReplacesTheScaledDamageOfTheCaster()
    {
        SparkAbility spark = new SparkAbility();

        string description = new SparkAbilityCastDescriptor("ability-SparkAbility.cast").GetDescription(_hero, spark);

        Assert.Equal($"Deals {spark.GetScaledDamage(_hero)} Magical damage", description);
    }

    [Fact]
    public void Spark_ScalesWithTheCaster()
    {
        SparkAbility spark = new SparkAbility();
        Hero weakHero = new Hero(Guid.NewGuid(), "Weak", 100, 100);
        SparkAbilityCastDescriptor descriptor = new SparkAbilityCastDescriptor("ability-SparkAbility.cast");

        Assert.True(spark.GetScaledDamage(_hero) > spark.GetScaledDamage(weakHero));
        Assert.Contains($" {spark.GetScaledDamage(_hero)} ", descriptor.GetDescription(_hero, spark));
        Assert.Contains($" {spark.GetScaledDamage(weakHero)} ", descriptor.GetDescription(weakHero, spark));
    }

    [Fact]
    public void MysticAugment_ReplacesTheQualityImprovementOfTheCaster()
    {
        MysticAugmentAbility mysticAugment = new MysticAugmentAbility();

        string description = new MysticAugmentAbilityCastDescriptor("ability-MysticAugmentAbility.cast").GetDescription(_hero, mysticAugment);

        Assert.Equal($"Improve a potion or wand's quality by {mysticAugment.GetAdjustedQualityImprovement(_hero)}", description);
    }

    [Fact]
    public void RottingFeast_ReplacesTheHealingRangeOfTheCaster()
    {
        RottingFeastAbility rottingFeast = new RottingFeastAbility();

        string description = new RottingFeastAbilityCastDescriptor("ability-RottingFeastAbility.cast").GetDescription(_hero, rottingFeast);

        string hp = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(CharacterResource.Hp).GetColoredSymbolString();
        Assert.Equal($"Restore {rottingFeast.GetMinHealing(_hero)}-{rottingFeast.GetMaxHealing(_hero)}{hp} (depending on item condition & quality)", description);
    }

    [Fact]
    public void Berrycraft_IsTheTextAlone()
    {
        string description = new BerrycraftAbilityCastDescriptor("ability-BerrycraftAbility.cast").GetDescription(_hero, new BerrycraftAbility());

        Assert.Equal("Create a random magical berry", description);
    }
}
