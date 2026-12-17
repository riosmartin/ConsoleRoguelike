namespace ConsoleRoguelike.GameRules.Tests.Characters.Actions;

public class ExecuteConversationChoiceActionTests
{
    private readonly TestConversationChoice _choice = new TestConversationChoice();
    private readonly Dialog _dialog;
    private readonly TestPlayer _player = new TestPlayer();
    private readonly World _world = new TestWorldBuilder().Build();

    public ExecuteConversationChoiceActionTests()
    {
        _dialog = new Dialog(new TestHumanoid(conversation: new Conversation(new ConversationPage(new List<ConversationChoice> { _choice }))));
    }

    [Fact]
    public void Constructor_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new ExecuteConversationChoiceAction(null, _choice));
        Assert.Throws<ArgumentNullException>(() => new ExecuteConversationChoiceAction(_dialog, null));
    }

    [Fact]
    public void Costs_IsFreeAndDoesNotConsumeTheTurn()
    {
        ExecuteConversationChoiceAction action = new ExecuteConversationChoiceAction(_dialog, _choice);

        Assert.Empty(action.GetActionCosts(_player));
        Assert.False(action.ConsumesTurn);
    }

    [Fact]
    public void Validate_OnlyThePlayerCanChoose()
    {
        ExecuteConversationChoiceAction action = new ExecuteConversationChoiceAction(_dialog, _choice);

        Assert.IsType<SuccessfulActionResult>(action.Validate(_player, _world));
        Assert.IsType<InvalidPerformerResult>(action.Validate(new TestHumanoid(), _world));
    }

    [Fact]
    public void Perform_ExecutesTheChoiceAndEmitsEvent()
    {
        EventBag eventBag = new EventBag();

        new ExecuteConversationChoiceAction(_dialog, _choice).Perform(_player, _world, eventBag);

        Assert.Equal(1, _choice.ExecutionCount);
        ConversationChoiceExecutedEvent executed = Assert.IsType<ConversationChoiceExecutedEvent>(Assert.Single(eventBag.Events));
        Assert.Same(_player, executed.Character);
        Assert.Same(_dialog, executed.Dialog);
        Assert.Same(_choice, executed.Choice);
    }
}
