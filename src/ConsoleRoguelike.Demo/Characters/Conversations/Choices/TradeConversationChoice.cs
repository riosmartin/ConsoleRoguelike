using ConsoleRoguelike.GameRules.Characters.Conversations;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters.Conversations.Choices;

public class TradeConversationChoice : ConversationChoice
{
    public string TextKey { get; }
    public int NextPage { get; }

    public TradeConversationChoice(string textKey, int nextPage)
    {
        TextKey = textKey;
        NextPage = nextPage;
    }

    public void Execute(Conversation conversation, World world, EventBag eventBag)
    {
        
    }
}

