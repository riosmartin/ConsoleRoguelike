using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation;

public class EventPresentationEngine
{
    private readonly RootScreen _rootScreen;
    private readonly Queue<Event> _pendingEvents = new Queue<Event>();
    //By the name of the event they present: every event looks for its presenter.
    private readonly Dictionary<string, Type> _eventPresenters = new Dictionary<string, Type>();
    private IEventPresenter _currentEventPresenter;
    public bool HasPendingEvents => _pendingEvents.Any();

    public EventPresentationEngine(RootScreen rootScreen)
    {
        _rootScreen = rootScreen;
        RegisterPresenters();
    }

    public bool IsPresenting => _currentEventPresenter is not null || HasPendingEvents;

    public void AddEvents(EventBag eventBag)
    {
        foreach (Event evt in eventBag.Events)
        {
            _pendingEvents.Enqueue(evt);
        }
    }

    private void RegisterPresenters()
    {
        var interfaceType = typeof(IEventPresenter);
        var types = AppDomain.CurrentDomain.GetAssemblies()
            .SelectMany(s => s.GetTypes())
            .Where(p => interfaceType.IsAssignableFrom(p) && !p.IsInterface && !p.IsAbstract);

        foreach (Type type in types)
        {
            _eventPresenters.TryAdd(type.BaseType.GenericTypeArguments[0].Name, type);
        }
    }

    private IEventPresenter GetEventPresenter(Event evt)
    {
        if (!_eventPresenters.TryGetValue(evt.GetType().Name, out Type presenterType))
            return null;

        IEventPresenter presenter = (IEventPresenter)Activator.CreateInstance(presenterType, evt);
        return presenter;
    }


    public void Update(TimeSpan delta, bool chainPresentations)
    {
        if (_currentEventPresenter is null)
        {
            if (!HasPendingEvents)
                return;

            while (_currentEventPresenter is null && HasPendingEvents)
            {
                Event evt = _pendingEvents.Dequeue();
                _currentEventPresenter = GetEventPresenter(evt);
            }

            if (_currentEventPresenter != null)
                _currentEventPresenter.Start(_rootScreen);
            else
                return;
        }

        _currentEventPresenter.Update(delta);

        if (_currentEventPresenter.Ended)
        {
            _currentEventPresenter.Dispose();
            _currentEventPresenter = null;
            
            if (!chainPresentations)
                return;

            Update(delta, true);
        }

    }
}