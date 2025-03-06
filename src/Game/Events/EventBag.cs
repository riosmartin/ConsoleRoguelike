namespace ConsoleRoguelike.GameRules.Events;

public class EventBag
{
    public readonly List<Event> Events;

    public EventBag()
    {
        Events = new List<Event>();
    }

    public void AddEvent(Event evt)
    {
        Events.Add(evt);
    }

    public void InsertEvent(Event evt, int index)
    {
        Events.Insert(index, evt);
    }

    public bool HasEvents()
    {
        return Events.Count > 0;
    }
}