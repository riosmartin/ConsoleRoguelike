using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Items.Instances.Food;

namespace ConsoleRoguelike.Application.Tests.EventPresentation.Presenters;

/// <summary>
/// With other players in the world, only what concerns this machine's hero is told in the second person: the other players'
/// actions aren't "You bought...".
/// </summary>
[Collection(SadConsoleCollection.Name)]
public class OtherPlayersEventPresentersTests
{
    private readonly Hero _bo = new Hero(Guid.NewGuid(), "Bo", 100, 100);
    private readonly RootScreen _root;
    private readonly Item _apple = DemoItemFactory.Create(typeof(Apple));

    public OtherPlayersEventPresentersTests()
    {
        _root = GameScreens.Create(new TestGameSession(new TestWorldBuilder().WithPlayer(_bo, new Point(6, 5)).Build()));
    }

    private string Present(Event evt)
    {
        EventBag bag = new EventBag();
        bag.AddEvent(evt);
        _root.EventPresentationEngine.AddEvents(bag);
        _root.EventPresentationEngine.Update(TimeSpan.FromMilliseconds(16), true);
        Assert.False(_root.EventPresentationEngine.IsPresenting);
        return GameScreens.LogText(_root);
    }

    [Fact]
    public void AnotherPlayersItems_AreNotTheHeros()
    {
        Assert.DoesNotContain("You", Present(new CharacterBoughtItemsEvent(_bo, new List<Item> { _apple }, 20)));
        Assert.DoesNotContain("You", Present(new CharacterDroppedItemsEvent(_bo, new List<Item> { _apple }, new Point(6, 5))));
        Assert.DoesNotContain("You", Present(new CharacterLootedItemsFromTileEvent(_bo, new List<Item> { _apple })));
    }

    [Fact]
    public void TheHerosOwnItems_AreStillTold()
    {
        Assert.Contains("You bought an", Present(new CharacterBoughtItemsEvent(_root.Session.Hero, new List<Item> { _apple }, 20)));
    }

    [Fact]
    public void HostilityTowardsAnotherPlayer_IsNotHostilityTowardsTheHero()
    {
        Citizen citizen = new Citizen(Guid.NewGuid(), "Cy");

        Assert.DoesNotContain("hostile to you", Present(new CharacterBecameHostileEvent(citizen, _bo)));
    }
}
