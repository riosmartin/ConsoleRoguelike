namespace ConsoleRoguelike.GameRules.Tests.Events;

public class EventRecordsTests
{
    // ItemThrowEvent belongs to the throwing feature, which is excluded from testing (docs/Architecture.md §10).
    public static TheoryData<Type> EventTypes => RecordConstructorAssertions.ConcreteSubtypesOf<Event>(typeof(ItemThrowEvent));

    [Theory]
    [MemberData(nameof(EventTypes))]
    public void Constructor_ExposesEveryArgumentThroughItsProperty(Type eventType)
    {
        RecordConstructorAssertions.AssertPropertiesMatchConstructorArguments(eventType);
    }

    [Theory]
    [MemberData(nameof(EventTypes))]
    public void Constructor_NullReferenceArgument_ThrowsArgumentNullException(Type eventType)
    {
        RecordConstructorAssertions.AssertReferenceArgumentsAreNullGuarded(eventType);
    }
}
