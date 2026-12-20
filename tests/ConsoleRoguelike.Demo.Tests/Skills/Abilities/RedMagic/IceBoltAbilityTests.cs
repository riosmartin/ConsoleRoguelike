using ConsoleRoguelike.Demo.Skills.Abilities.Events;

namespace ConsoleRoguelike.Demo.Tests.Skills.Abilities.RedMagic;

public class IceBoltAbilityTests
{
    [Fact]
    public void Bolt_StopsAtInterveningCharacter()
    {
        Hero caster = TestCharacters.CreateHero();
        Citizen blocker = TestCharacters.CreateCitizen();
        Citizen target = TestCharacters.CreateCitizen();
        World world = new TestWorldBuilder().WithInhabitant(caster, new Point(1, 1))
            .WithInhabitant(blocker, new Point(3, 1)).WithInhabitant(target, new Point(5, 1)).Build();
        EventBag events = new EventBag();
        IceBoltAbility ability = new IceBoltAbility();

        ability.Cast(caster, new Point(5, 1), world, events);

        IceBoltAbilityEvent shot = Assert.Single(events.Events.OfType<IceBoltAbilityEvent>());
        Assert.Equal(new[] { new Point(2, 1), new Point(3, 1) }, shot.Path);
        Assert.Same(blocker, shot.Target);
        Assert.Equal(30, shot.AttackResult.DamageDealt);
        Assert.Equal(100, target.GetResourceCurrentValue(CharacterResource.Hp));
    }

    [Fact]
    public void Bolt_StopsAtWall()
    {
        Hero caster = TestCharacters.CreateHero();
        World world = new TestWorldBuilder().WithInhabitant(caster, new Point(1, 1)).Build();
        world.CurrentMap.SetTile(3, 1, Tile.StoneWall);
        EventBag events = new EventBag();
        new IceBoltAbility().Cast(caster, new Point(5, 1), world, events);
        IceBoltAbilityEvent shot = Assert.Single(events.Events.OfType<IceBoltAbilityEvent>());
        Assert.Equal(new[] { new Point(2, 1), new Point(3, 1) }, shot.Path);
        Assert.Null(shot.Target);
    }
}
