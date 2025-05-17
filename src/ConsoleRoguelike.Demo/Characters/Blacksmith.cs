using ConsoleRoguelike.Demo.Characters.Conversations;
using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Conversations;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters;

public class Blacksmith : BaseHumanoid
{
    private static readonly ConversationChoice _tradeChoice = new TradeConversationChoice(ConversationChoices.TradeGeneric, null);
    private static readonly ConversationChoice _byeChoice = new ByeConversationChoice(ConversationChoices.GenericBye, null);
    private static readonly ConversationChoice _storyChoice = new ByeConversationChoice(ConversationChoices.GenericBye, null);
    private static readonly List<ConversationChoice> _choices = new List<ConversationChoice>() { _tradeChoice, _byeChoice };
    private static readonly ConversationPage _greetingsPage = new ConversationPage(ConversationPages.BlacksmithGreeting, ConversationPages.BlacksmithGreeting, _choices);
    private static readonly Conversation _conversation = new Conversation(new List<ConversationPage> { _greetingsPage });

    public Blacksmith(Guid id, string name) : base(id, name, 100, 50, _conversation)
    {

    }

    public override CharacterAction GetAction(World world)
    {
        return new PassAction();
    }
}