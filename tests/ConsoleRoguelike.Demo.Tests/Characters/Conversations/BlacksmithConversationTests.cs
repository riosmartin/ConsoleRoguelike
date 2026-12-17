namespace ConsoleRoguelike.Demo.Tests.Characters.Conversations;

/// <summary>
/// Covers the Blacksmith conversation and the Demo conversation choices.
/// </summary>
public class BlacksmithConversationTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly Blacksmith _blacksmith = new Blacksmith(Guid.NewGuid(), "Rickard");
    private readonly World _world = new TestWorldBuilder().Build();

    [Fact]
    public void HomePage_OffersTradeStoryAndBye()
    {
        ConversationPage homePage = new BlacksmithConversation().HomePage;

        Assert.IsType<BlacksmithConversationHomePage>(homePage);
        Assert.Collection(homePage.Choices,
                          x => Assert.IsType<TradeConversationChoice>(x),
                          x => Assert.IsType<BlacksmithStoryChoice>(x),
                          x => Assert.IsType<ByeConversationChoice>(x));
    }

    [Fact]
    public void StoryChoice_LeadsToTheStoryPage_WhichOnlyGoesBackHome()
    {
        BlacksmithStoryChoice storyChoice = new BlacksmithConversation().HomePage.Choices.OfType<BlacksmithStoryChoice>().Single();

        BlacksmithConversationStoryPage storyPage = Assert.IsType<BlacksmithConversationStoryPage>(storyChoice.NextPage);
        Assert.IsType<GoToHomeConversationChoice>(Assert.Single(storyPage.Choices));
    }

    [Fact]
    public void Dialog_StartsOnTheHomePage()
    {
        Dialog dialog = new Dialog(_blacksmith);

        Assert.Same(_blacksmith.Conversation.HomePage, dialog.CurrentPage);
    }

    [Fact]
    public void ChangePageChoice_MovesTheDialogToItsPageAndEmitsAnEvent()
    {
        Dialog dialog = new Dialog(_blacksmith);
        BlacksmithStoryChoice storyChoice = dialog.CurrentPage.Choices.OfType<BlacksmithStoryChoice>().Single();

        storyChoice.Execute(dialog, _world, _eventBag);

        Assert.Same(storyChoice.NextPage, dialog.CurrentPage);
        Assert.Equal(new ConversationPageChangedEvent(dialog, storyChoice.NextPage), Assert.Single(_eventBag.Events));
    }

    [Fact]
    public void GoToHomeChoice_MovesTheDialogBackToTheHomePage()
    {
        Dialog dialog = new Dialog(_blacksmith);
        dialog.SetPage(new BlacksmithConversationStoryPage(), _eventBag);

        new GoToHomeConversationChoice().Execute(dialog, _world, _eventBag);

        Assert.Same(_blacksmith.Conversation.HomePage, dialog.CurrentPage);
        Assert.Equal(new ConversationPageChangedEvent(dialog, _blacksmith.Conversation.HomePage), _eventBag.Events.Last());
    }

    public static TheoryData<ConversationChoice> ChoicesHandledByTheInterface => new TheoryData<ConversationChoice>
    {
        new ByeConversationChoice(),
        new TradeConversationChoice(),
    };

    [Theory]
    [MemberData(nameof(ChoicesHandledByTheInterface))]
    public void ByeAndTradeChoices_DoNotChangeTheDialog(ConversationChoice choice)
    {
        Dialog dialog = new Dialog(_blacksmith);
        ConversationPage page = dialog.CurrentPage;

        choice.Execute(dialog, _world, _eventBag);

        Assert.Same(page, dialog.CurrentPage);
        Assert.Empty(_eventBag.Events);
    }

    [Fact]
    public void ChangePageChoice_NullPage_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new ChangePageConversationChoice(null));
    }

    [Fact]
    public void ExecuteConversationChoiceAction_HeroChoosesTheStory_DialogMovesAndTheChoiceIsReported()
    {
        Hero hero = TestCharacters.CreateHero();
        Dialog dialog = new Dialog(_blacksmith);
        BlacksmithStoryChoice storyChoice = dialog.CurrentPage.Choices.OfType<BlacksmithStoryChoice>().Single();
        ExecuteConversationChoiceAction action = new ExecuteConversationChoiceAction(dialog, storyChoice);

        Assert.IsType<SuccessfulActionResult>(action.Validate(hero, _world));
        hero.PerformAction(action, _world, _eventBag);

        Assert.IsType<BlacksmithConversationStoryPage>(dialog.CurrentPage);
        Assert.Equal(new ConversationChoiceExecutedEvent(hero, dialog, storyChoice), _eventBag.Events.Last());
    }
}
