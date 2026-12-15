namespace ConsoleRoguelike.Demo.Tests.Characters.AI;

public class WaitWhileHostileBehaviorTests
{
    [Fact]
    public void GetAction_StaysOnlyWhileItIsHostileToSomeoneOnTheMap()
    {
        Citizen citizen = TestCharacters.CreateCitizen();
        Hero hero = TestCharacters.CreateHero();
        World world = new TestWorldBuilder().WithInhabitant(citizen, new Point(2, 2)).WithInhabitant(hero, new Point(9, 9)).Build();
        WaitWhileHostileBehavior behavior = new WaitWhileHostileBehavior();
        Assert.Null(behavior.GetAction(citizen, world));

        citizen.BecomeHostileTo(hero, new EventBag());
        Assert.IsType<PassAction>(behavior.GetAction(citizen, world));

        world.CurrentMap.RemoveInhabitant(hero);
        Assert.Null(behavior.GetAction(citizen, world));
    }
}
