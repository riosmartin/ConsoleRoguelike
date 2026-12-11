using ConsoleRoguelike.Application.EventPresentation;
using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;

namespace ConsoleRoguelike.Application.Tests.EventPresentation;

[Collection(SadConsoleCollection.Name)]
public class EventPresentationEngineTests
{
    private static readonly TimeSpan Frame = TimeSpan.FromMilliseconds(16);

    private readonly Citizen _first = new Citizen(Guid.NewGuid(), "First");
    private readonly Citizen _second = new Citizen(Guid.NewGuid(), "Second");
    private readonly RootScreen _root;
    private readonly EventPresentationEngine _engine;

    public EventPresentationEngineTests()
    {
        _root = GameScreens.Create(new TestWorldBuilder().WithInhabitant(_first, new Point(8, 8)).WithInhabitant(_second, new Point(9, 9)).Build());
        _engine = _root.EventPresentationEngine;
    }

    private static EventBag Bag(params Event[] events)
    {
        EventBag bag = new EventBag();
        foreach (Event evt in events)
        {
            bag.AddEvent(evt);
        }
        return bag;
    }

    [Fact]
    public void Settled_HasNothingToPresent()
    {
        Assert.False(_engine.IsPresenting);
        Assert.False(_engine.HasPendingEvents);
    }

    [Fact]
    public void AddEvents_QueuesThemForPresentation()
    {
        _engine.AddEvents(Bag(new CharacterDiedEvent(_first)));

        Assert.True(_engine.HasPendingEvents);
        Assert.True(_engine.IsPresenting);
    }

    [Fact]
    public void Update_WithoutEvents_DoesNothing()
    {
        _engine.Update(Frame, true);

        Assert.False(_engine.IsPresenting);
    }

    [Fact]
    public void Update_EventsWithoutPresenter_AreSkipped()
    {
        _engine.AddEvents(Bag(new CharacterStatChangedEvent(_first, CharacterStat.Dodge, 1), new CharacterGoldChangedEvent(_first, 5)));

        _engine.Update(Frame, false);

        Assert.False(_engine.IsPresenting);
    }

    [Fact]
    public void Update_WithoutChaining_PresentsOneEventPerUpdate()
    {
        _engine.AddEvents(Bag(new CharacterDiedEvent(_first), new CharacterDiedEvent(_second)));

        _engine.Update(Frame, false);
        Assert.Contains("First died!", GameScreens.LogText(_root));
        Assert.DoesNotContain("Second died!", GameScreens.LogText(_root));
        Assert.True(_engine.IsPresenting);

        _engine.Update(Frame, false);
        Assert.Contains("Second died!", GameScreens.LogText(_root));
        Assert.False(_engine.IsPresenting);
    }

    [Fact]
    public void Update_WithChaining_PresentsEveryFinishedEventAtOnce()
    {
        _engine.AddEvents(Bag(new CharacterDiedEvent(_first), new CharacterStatChangedEvent(_first, CharacterStat.Dodge, 1), new CharacterDiedEvent(_second)));

        _engine.Update(Frame, true);

        Assert.Contains("First died!", GameScreens.LogText(_root));
        Assert.Contains("Second died!", GameScreens.LogText(_root));
        Assert.False(_engine.IsPresenting);
    }

    [Fact]
    public void Update_PresentsEventsInOrder()
    {
        _engine.AddEvents(Bag(new CharacterDiedEvent(_second), new CharacterDiedEvent(_first)));

        _engine.Update(Frame, true);

        List<string> log = ScreenText.Lines(_root.MainScreen.LogScreen);
        Assert.True(log.FindIndex(x => x.Contains("Second died!")) < log.FindIndex(x => x.Contains("First died!")));
    }
}
