using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Conversations;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Characters.Conversations.Blacksmith;
using ConsoleRoguelike.Demo.Characters.Conversations.Choices;

namespace ConsoleRoguelike.Application.Tests.Presentation.Identities.Characters.Conversations;

/// <summary>
/// <c>GetText</c> of <see cref="ConversationPageIdentityProvider"/> and <see cref="ConversationChoiceIdentityProvider"/>:
/// the identity text rendered through the conversation descriptor.
/// </summary>
public class ConversationTextsTests
{
    private readonly Hero _hero = new Hero(Guid.NewGuid(), "Hero", 100, 100);
    private readonly Blacksmith _blacksmith = new Blacksmith(Guid.NewGuid(), "Rickard");

    [Fact]
    public void PageGetText_RealPage_ReturnsItsIdentityText()
    {
        ConversationPage homePage = _blacksmith.Conversation.HomePage;
        ConversationPageIdentityProvider provider = GameIdentities.Instance.ConversationPageIdentityProvider;

        Assert.Equal(provider.GetIdentity(homePage).Text, provider.GetText(_hero, _blacksmith, homePage));
    }

    [Fact]
    public void ChoiceGetText_RealChoice_ReturnsItsIdentityText()
    {
        ConversationChoiceIdentityProvider provider = GameIdentities.Instance.ConversationChoiceIdentityProvider;
        ByeConversationChoice bye = new ByeConversationChoice();

        Assert.Equal(provider.GetIdentity(bye).Text, provider.GetText(_hero, _blacksmith, bye));
    }

    [Fact]
    public void ChoiceGetText_SubclassOfAKnownChoice_UsesTheSubclassText()
    {
        ConversationChoiceIdentityProvider provider = GameIdentities.Instance.ConversationChoiceIdentityProvider;
        BlacksmithStoryChoice storyChoice = new BlacksmithStoryChoice(new BlacksmithConversationStoryPage());

        Assert.Equal(provider.GetIdentity(storyChoice).Text, provider.GetText(_hero, _blacksmith, storyChoice));
        Assert.NotEqual(provider.GetIdentity(new GoToHomeConversationChoice()).Text, provider.GetText(_hero, _blacksmith, storyChoice));
    }

    [Fact]
    public void GetText_ReplacesCommonResourceTokens()
    {
        ConversationPageIdentityProvider provider = new ConversationPageIdentityProvider(new Dictionary<Type, ConversationPageIdentity>
        {
            { typeof(BlacksmithConversationHomePage), new ConversationPageIdentity("Rest to recover {hp}") },
        });

        string text = provider.GetText(_hero, _blacksmith, new BlacksmithConversationHomePage());

        string hpSymbol = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(CharacterResource.Hp).GetColoredSymbolString();
        Assert.Equal($"Rest to recover {hpSymbol}", text);
    }
}
