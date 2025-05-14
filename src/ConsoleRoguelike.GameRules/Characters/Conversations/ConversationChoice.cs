using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Conversations;

public interface ConversationChoice
{
    public string TextKey { get; }
    public int NextPage { get; }
    public void Execute(Conversation conversation, World world, EventBag eventBag);
}

