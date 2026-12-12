namespace ConsoleRoguelike.Demo.Tests.Characters.Conversations;

public class GuardConversationTests
{
    [Fact]
    public void HomePage_OnlyOffersToLeave()
    {
        ConversationPage homePage = new GuardConversation().HomePage;

        Assert.IsType<GuardConversationHomePage>(homePage);
        Assert.IsType<LeaveConversationChoice>(Assert.Single(homePage.Choices));
    }

    [Fact]
    public void EveryGuard_HasTheGuardConversation()
    {
        Assert.IsType<GuardConversation>(new Guard(Guid.NewGuid(), "Tom").Conversation);
        Assert.IsType<GuardConversation>(new Guard(Guid.NewGuid(), "Anna").Conversation);
    }

    [Fact]
    public void LeaveChoice_DoesNotChangeTheDialog()
    {
        Dialog dialog = new Dialog(new Guard(Guid.NewGuid(), "Tom"));
        ConversationPage page = dialog.CurrentPage;
        EventBag eventBag = new EventBag();

        page.Choices.Single().Execute(dialog, new TestWorldBuilder().Build(), eventBag);

        Assert.Same(page, dialog.CurrentPage);
        Assert.Empty(eventBag.Events);
    }
}
