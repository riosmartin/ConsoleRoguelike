using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.EventPresentation;

public class EventPresentationEngine
{
    private readonly RootScreen _rootScreen;
    private readonly Queue<Event> _pendingEvents = new Queue<Event>();
    private readonly List<Type> _eventPresenters = new List<Type>();
    private IEventPresenter _currentEventPresenter;
    public bool HasPendingEvents => _pendingEvents.Any();

    public EventPresentationEngine(RootScreen rootScreen)
    {
        _rootScreen = rootScreen;
        RegisterPresenters();
    }

    public bool IsPresenting => _currentEventPresenter is not null;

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
            _eventPresenters.Add(type);
        }
    }

    private IEventPresenter GetEventPresenter(Event evt)
    {
        Type presenterType = _eventPresenters.FirstOrDefault(presenter => presenter.BaseType.GenericTypeArguments[0].Name == evt.GetType().Name);
        if (presenterType is null)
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

            Event evt = _pendingEvents.Dequeue();

            _currentEventPresenter = GetEventPresenter(evt);
            if (_currentEventPresenter != null)
            {
                _currentEventPresenter.Start(_rootScreen);
            }
            else
            {
                _rootScreen.MainScreen.LogScreen.PrintMessage($"Evt {evt.GetType().Name} could not be presented");
                return;
            }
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