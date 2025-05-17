using ConsoleRoguelike.GameRules.Characters.Conversations;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters.Conversations.Choices;

public class ByeConversationChoice : ConversationChoice
{
    public string TextKey { get; }
    public string NextPageKey { get; }

    public ByeConversationChoice(string textKey, string nextPageKey)
    {
        TextKey = textKey ?? throw new ArgumentNullException(nameof(textKey));
        NextPageKey = nextPageKey;
    }

    public void Execute(Dialog dialog, World world, EventBag eventBag)
    {
        
    }
}

