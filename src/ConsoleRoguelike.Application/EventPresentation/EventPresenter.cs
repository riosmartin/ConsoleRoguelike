using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation;

public abstract class EventPresenter<T> : IEventPresenter where T : Event
{
    protected T _evt;
    protected RootScreen _rootScreen;

    public EventPresenter(Event evt)
    {
        _evt = (T)evt;
    }

    public abstract bool Ended { get; }

    public void Start(RootScreen rootScreen)
    {
        _rootScreen = rootScreen;
        Start();
    }

    public abstract void Dispose();
    public abstract void Update(TimeSpan delta);
    protected abstract void Start();
}