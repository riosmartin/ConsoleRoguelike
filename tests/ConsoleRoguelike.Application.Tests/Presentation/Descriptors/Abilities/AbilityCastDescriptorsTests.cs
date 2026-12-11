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

        string description = new SparkAbilityCastDescriptor("Deals {ScaledDamage} damage").GetDescription(_hero, spark);

        Assert.Equal($"Deals {spark.GetScaledDamage(_hero)} damage", description);
    }

    [Fact]
    public void Spark_TokenIsCaseInsensitive()
    {
        SparkAbility spark = new SparkAbility();

        Assert.Equal($"{spark.GetScaledDamage(_hero)}", new SparkAbilityCastDescriptor("{scaleddamage}").GetDescription(_hero, spark));
    }

    [Fact]
    public void Spark_ScalesWithTheCaster()
    {
        SparkAbility spark = new SparkAbility();
        Hero weakHero = new Hero(Guid.NewGuid(), "Weak", 100, 100);
        SparkAbilityCastDescriptor descriptor = new SparkAbilityCastDescriptor("{ScaledDamage}");

        int strongDamage = int.Parse(descriptor.GetDescription(_hero, spark));
        int weakDamage = int.Parse(descriptor.GetDescription(weakHero, spark));

        Assert.True(strongDamage > weakDamage);
    }

    [Fact]
    public void MysticAugment_ReplacesTheQualityImprovementOfTheCaster()
    {
        MysticAugmentAbility mysticAugment = new MysticAugmentAbility();

        string description = new MysticAugmentAbilityCastDescriptor("Improve by {QUALITYIMPROVEMENT}").GetDescription(_hero, mysticAugment);

        Assert.Equal($"Improve by {mysticAugment.GetAdjustedQualityImprovement(_hero)}", description);
    }

    [Fact]
    public void RottingFeast_ReplacesTheHealingRangeOfTheCaster()
    {
        RottingFeastAbility rottingFeast = new RottingFeastAbility();

        string description = new RottingFeastAbilityCastDescriptor("Restore {MinHealing}-{maxhealing}").GetDescription(_hero, rottingFeast);

        Assert.Equal($"Restore {rottingFeast.GetMinHealing(_hero)}-{rottingFeast.GetMaxHealing(_hero)}", description);
    }

    [Fact]
    public void Berrycraft_KeepsTheTemplateAndReplacesCommonTokens()
    {
        string description = new BerrycraftAbilityCastDescriptor("Create a berry {greenMana}").GetDescription(_hero, new BerrycraftAbility());

        string greenMana = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(CharacterResource.GreenMana).GetColoredSymbolString();
        Assert.Equal($"Create a berry {greenMana}", description);
    }
}
