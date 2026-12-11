namespace ConsoleRoguelike.GameRules.Tests.Events;

public class EventBagTests
{
    private readonly EventBag _eventBag = new EventBag();

    [Fact]
    public void NewEventBag_HasNoEvents()
    {
        Assert.Empty(_eventBag.Events);
        Assert.False(_eventBag.HasEvents());
    }

    [Fact]
    public void AddEvent_AppendsEventsInOrder()
    {
        _eventBag.AddEvent(new TestEvent(1));
        _eventBag.AddEvent(new TestEvent(2));

        Assert.True(_eventBag.HasEvents());
        Assert.Equal(new Event[] { new TestEvent(1), new TestEvent(2) }, _eventBag.Events);
    }

    [Fact]
    public void InsertEvent_PlacesTheEventAtTheGivenIndex()
    {
        _eventBag.AddEvent(new TestEvent(1));
        _eventBag.AddEvent(new TestEvent(3));

        _eventBag.InsertEvent(new TestEvent(2), 1);

        Assert.Equal(new Event[] { new TestEvent(1), new TestEvent(2), new TestEvent(3) }, _eventBag.Events);
    }

    [Fact]
    public void InsertEvent_AtTheEnd_BehavesLikeAddEvent()
    {
        _eventBag.AddEvent(new TestEvent(1));

        _eventBag.InsertEvent(new TestEvent(2), _eventBag.Events.Count);

        Assert.Equal(new TestEvent(2), _eventBag.Events.Last());
    }

    [Fact]
    public void InsertEvent_OutOfRangeIndex_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => _eventBag.InsertEvent(new TestEvent(1), 1));
    }
}
