using ConsoleRoguelike.Demo.Items.Instances.Potions;
using ConsoleRoguelike.Demo.Skills.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Buffs;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Gathering;

namespace ConsoleRoguelike.Demo.Tests.Skills.Abilities;

public class ExpandedSkillTests
{
    [Fact]
    public void LeapCrossesWaterAndSmallObstaclesButNotWalls()
    {
        Hero hero = new(Guid.NewGuid(), "Ana", 100);
        LeapAbility leap = new();
        World world = new TestWorldBuilder().WithInhabitant(hero, new Point(5, 5))
            .WithTile(new Point(6, 5), Tile.Water).WithTile(new Point(7, 5), Tile.Boulder)
            .WithTile(new Point(5, 6), Tile.StoneWall).WithAbilities(leap).Build();
        hero.AlterBaseSkill(CharacterSkill.Athletics, 20, new EventBag());
        Assert.IsType<SuccessfulActionResult>(new CastTileTargetAbilityAction(leap, new Point(9, 5)).Validate(hero, world));
        Assert.IsType<InvalidTargetResult>(new CastTileTargetAbilityAction(leap, new Point(5, 8)).Validate(hero, world));
        Assert.IsType<OutOfRangeResult>(new CastTileTargetAbilityAction(leap, new Point(10, 5)).Validate(hero, world));
        Assert.Equal(4, new ShadowstepAbility().Range);
    }

    [Theory]
    [InlineData(AttackType.Melee, 2f)]
    [InlineData(AttackType.Ranged, 1.5f)]
    public void UndetectedAttackGetsBackstabAndEndsStealth(AttackType type, float multiplier)
    {
        Hero hero = new(Guid.NewGuid(), "Ana", 100);
        Wolf target = new(Guid.NewGuid());
        World world = new TestWorldBuilder().WithInhabitant(hero, new Point(5, 5))
            .WithInhabitant(target, new Point(6, 5)).WithAbilities(new StealthAbility()).Build();
        EventBag events = new();
        hero.AddBuff(new StealthBuff(), events);
        Attack attack = new(hero, type, DamageType.Physical, 10, 100, 0, null);
        StealthCombat.PrepareAttack(attack, target, world, events);
        Assert.Equal(multiplier, attack.BackstabMultiplier);
        Assert.Null(hero.GetBuff<StealthBuff>());
        Assert.Equal(5, hero.GetAbilityCooldown(new StealthAbility(), world.CurrentRound));
    }

    [Fact]
    public void PotionPassiveFollowsEffectiveSkillAndUsefulDrinkingTrainsAlchemy()
    {
        Hero hero = new(Guid.NewGuid(), "Ana", 100);
        World world = new TestWorldBuilder().WithInhabitant(hero, new Point(5, 5))
            .WithAbilities(new EfficientPotionsAbility()).Build();
        EventBag events = new();
        hero.AlterBaseSkill(CharacterSkill.Alchemy, 24, events);
        hero.AlterBonusSkill(CharacterSkill.Alchemy, 1, events);
        LightHealingPotion potion = new(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(100));
        Assert.Equal(25, hero.GetStat(CharacterStat.PotionEfficiency));
        Assert.Equal(25, potion.GetRestoration(hero, LightHealingPotion.BaseRestoration));
        hero.AlterResourceCurrentValue(CharacterResource.Hp, -50, events);
        potion.Use(hero, world, events);
        Assert.Equal(75, hero.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Equal(2, SkillExperience.CurrentXp(hero.GetBaseSkill(CharacterSkill.Alchemy)));
        hero.AlterBonusSkill(CharacterSkill.Alchemy, -1, events);
        Assert.Equal(0, hero.GetStat(CharacterStat.PotionEfficiency));
    }

    [Fact]
    public void ResilienceAndGatheringPowerFollowTheirSpecifiedScaling()
    {
        Hero hero = new(Guid.NewGuid(), "Ana", 100);
        EventBag events = new();
        hero.AlterStat(CharacterStat.Resilience, 25, events);
        Assert.Equal(75, AttackResolution.GetDamageAfterResistance(hero, 100, DamageType.Magical));
        Assert.Equal(100, AttackResolution.GetDamageAfterResistance(hero, 100, DamageType.True));
        Assert.Equal(0.5, GatheringRules.GetDepletionChance(hero));
        hero.AlterStat(CharacterStat.GatheringPower, 100, events);
        Assert.Equal(0.25, GatheringRules.GetDepletionChance(hero));
        hero.AlterStat(CharacterStat.GatheringPower, 100, events);
        Assert.Equal(0.125, GatheringRules.GetDepletionChance(hero));
    }
}