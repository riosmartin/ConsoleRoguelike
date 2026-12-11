namespace ConsoleRoguelike.GameRules.Tests.Characters.Actions.Results;

public class ActionResultRecordsTests
{
    public static TheoryData<Type> ActionResultTypes => RecordConstructorAssertions.ConcreteSubtypesOf<ActionResult>();

    [Theory]
    [MemberData(nameof(ActionResultTypes))]
    public void Constructor_ExposesEveryArgumentThroughItsProperty(Type resultType)
    {
        RecordConstructorAssertions.AssertPropertiesMatchConstructorArguments(resultType);
    }

    [Theory]
    [MemberData(nameof(ActionResultTypes))]
    public void Constructor_NullReferenceArgument_ThrowsArgumentNullException(Type resultType)
    {
        // Messages are free text and may be null.
        RecordConstructorAssertions.AssertReferenceArgumentsAreNullGuarded(resultType, typeof(string));
    }

    [Fact]
    public void InvalidActionResult_AcceptsNullMessage()
    {
        Assert.Null(new InvalidActionResult(null).Message);
    }

    [Fact]
    public void ResultsWithoutData_AreEqualByValue()
    {
        Assert.Equal(new SuccessfulActionResult(), new SuccessfulActionResult());
        Assert.NotEqual<ActionResult>(new SuccessfulActionResult(), new OutOfRangeResult());
    }
}
