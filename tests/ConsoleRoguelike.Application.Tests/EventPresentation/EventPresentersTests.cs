using System.Reflection;
using System.Runtime.CompilerServices;
using ConsoleRoguelike.Application.EventPresentation;
using ConsoleRoguelike.Application.Screens;

namespace ConsoleRoguelike.Application.Tests.EventPresentation;

/// <summary>
/// Invariants of the presenter registry that <see cref="EventPresentationEngine"/> builds by reflection:
/// it matches an event to the presenter whose <see cref="EventPresenter{T}"/> argument has the same simple type name,
/// and creates it with <c>Activator.CreateInstance(presenterType, evt)</c>.
/// </summary>
public class EventPresentersTests
{
    private static readonly Assembly ApplicationAssembly = typeof(RootScreen).Assembly;

    private static IEnumerable<Type> PresenterTypes => ApplicationAssembly.GetTypes()
                                                                          .Where(x => typeof(IEventPresenter).IsAssignableFrom(x) && x.IsClass && !x.IsAbstract);

    private static IEnumerable<Type> EventTypes => new[] { typeof(Event).Assembly, DemoTypes.DemoAssembly }
                                                       .SelectMany(x => x.GetTypes())
                                                       .Where(x => x.IsSubclassOf(typeof(Event)) && !x.IsAbstract);

    private static Type GetPresentedEventType(Type presenterType)
    {
        return presenterType.BaseType.GetGenericArguments().Single();
    }

    public static TheoryData<Type> Presenters
    {
        get
        {
            TheoryData<Type> data = new TheoryData<Type>();
            foreach (Type presenterType in PresenterTypes.OrderBy(x => x.Name))
            {
                data.Add(presenterType);
            }
            return data;
        }
    }

    [Fact]
    public void ThereArePresenters()
    {
        Assert.NotEmpty(PresenterTypes);
    }

    [Theory]
    [MemberData(nameof(Presenters))]
    public void Presenter_DirectlyExtendsEventPresenterOfAConcreteEvent(Type presenterType)
    {
        Assert.True(presenterType.BaseType.IsGenericType);
        Assert.Equal(typeof(EventPresenter<>), presenterType.BaseType.GetGenericTypeDefinition());
        Type eventType = GetPresentedEventType(presenterType);
        Assert.True(eventType.IsSubclassOf(typeof(Event)) && !eventType.IsAbstract, $"{presenterType.Name} presents {eventType.Name}, which is not a concrete event");
    }

    [Theory]
    [MemberData(nameof(Presenters))]
    public void Presenter_CanBeCreatedTheWayTheEngineCreatesIt(Type presenterType)
    {
        Event evt = (Event)RuntimeHelpers.GetUninitializedObject(GetPresentedEventType(presenterType));

        IEventPresenter presenter = (IEventPresenter)Activator.CreateInstance(presenterType, evt);

        Assert.IsType(presenterType, presenter);
    }

    [Fact]
    public void EveryEvent_HasAtMostOnePresenter()
    {
        List<string> eventsWithSeveralPresenters = PresenterTypes.GroupBy(x => GetPresentedEventType(x).Name)
                                                                 .Where(x => x.Count() > 1)
                                                                 .Select(x => x.Key)
                                                                 .ToList();

        Assert.Empty(eventsWithSeveralPresenters);
    }

    [Fact]
    public void EventTypeNames_AreUniqueAcrossGameRulesAndDemo()
    {
        List<string> duplicatedNames = EventTypes.GroupBy(x => x.Name)
                                                 .Where(x => x.Count() > 1)
                                                 .Select(x => x.Key)
                                                 .ToList();

        Assert.Empty(duplicatedNames);
    }

    [Fact]
    public void EveryPresentedEvent_IsAGameRulesOrDemoEvent()
    {
        HashSet<Type> eventTypes = EventTypes.ToHashSet();

        Assert.All(PresenterTypes, x => Assert.Contains(GetPresentedEventType(x), eventTypes));
    }
}
