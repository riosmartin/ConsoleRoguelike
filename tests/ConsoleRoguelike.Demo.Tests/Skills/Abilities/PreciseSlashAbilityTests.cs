using ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Skills.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Characters.Bodies;

namespace ConsoleRoguelike.Demo.Tests.Skills.Abilities;

public class PreciseSlashAbilityTests
{
    [Fact]
    public void RequiresEffectiveSwordSkillAndEquipment_UsesNormalAttackAndCooldown()
    {
        Hero hero = new(Guid.NewGuid(), "Ana", 100);
        Wolf target = new(Guid.NewGuid());
        PreciseSlashAbility ability = new();
        Point targetTile = new(6, 5);
        World world = new TestWorldBuilder().WithInhabitant(hero, new Point(5, 5)).WithInhabitant(target, targetTile)
            .WithAbilities(ability).Build();
        EventBag events = new();
        CastTileTargetAbilityAction cast = new(ability, targetTile, target);
        Assert.IsType<NotEnoughSkillResult>(cast.Validate(hero, world));
        hero.AlterBonusSkill(CharacterSkill.Swords, 12, events);
        Assert.IsType<SwordRequiredResult>(cast.Validate(hero, world));

        ShortSword sword = new(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(50), Material.Iron);
        hero.AddItem(sword);
        hero.EquipItem(sword, BodyPart.MainHand, events);
        Assert.IsType<SuccessfulActionResult>(cast.Validate(hero, world));
        cast.Perform(hero, world, events);
        Assert.Single(events.Events.OfType<MeleeAttackEvent>());
        Assert.True(hero.GetBaseSkill(CharacterSkill.Swords) > 0);
        Assert.IsType<AbilityOnCooldownResult>(cast.Validate(hero, world));
        hero.AlterBonusSkill(CharacterSkill.Swords, -12, events);
        Assert.IsType<NotEnoughSkillResult>(cast.Validate(hero, world));
        hero.AlterBonusSkill(CharacterSkill.Swords, 12, events);
        Assert.IsType<AbilityOnCooldownResult>(cast.Validate(hero, world));
        world.AdvanceRounds(ability.Cooldown, events);
        Assert.Equal(0, hero.GetAbilityCooldown(ability, world.CurrentRound));
    }
}
