namespace ConsoleRoguelike.GameRules.Tests.Characters.Conversations;

public class DialogTests
{
    private readonly ConversationPage _homePage = new ConversationPage(new List<ConversationChoice> { new TestConversationChoice() });
    private readonly ConversationPage _otherPage = new ConversationPage(new List<ConversationChoice>());

    private TestHumanoid CreateInterlocutor()
    {
        return new TestHumanoid(conversation: new Conversation(_homePage));
    }

    [Fact]
    public void ConversationAndPage_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new Conversation(null));
        Assert.Throws<ArgumentNullException>(() => new ConversationPage(null));
    }

    [Fact]
    public void ConversationPage_ExposesItsChoices()
    {
        TestConversationChoice choice = new TestConversationChoice();

        Assert.Equal(new ConversationChoice[] { choice }, new ConversationPage(new List<ConversationChoice> { choice }).Choices);
    }

    [Fact]
    public void Constructor_NullInterlocutor_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new Dialog(null));
    }

    [Fact]
    public void Constructor_StartsOnTheInterlocutorHomePage()
    {
        TestHumanoid interlocutor = CreateInterlocutor();

        Dialog dialog = new Dialog(interlocutor);

        Assert.Same(interlocutor, dialog.Interlocutor);
        Assert.Same(_homePage, dialog.CurrentPage);
        Assert.Same(_homePage, dialog.GetHomePage());
    }

    [Fact]
    public void SetPage_ChangesTheCurrentPageAndEmitsEvent()
    {
        Dialog dialog = new Dialog(CreateInterlocutor());
        EventBag eventBag = new EventBag();

        dialog.SetPage(_otherPage, eventBag);

        Assert.Same(_otherPage, dialog.CurrentPage);
        Assert.Same(_homePage, dialog.GetHomePage());
        ConversationPageChangedEvent changed = Assert.IsType<ConversationPageChangedEvent>(Assert.Single(eventBag.Events));
        Assert.Same(dialog, changed.Dialog);
        Assert.Same(_otherPage, changed.NewPage);
    }
}
