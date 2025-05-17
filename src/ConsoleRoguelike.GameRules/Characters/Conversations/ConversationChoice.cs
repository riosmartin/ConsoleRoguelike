using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Conversations;

public interface ConversationChoice
{
    public string TextKey { get; }
    public string NextPageKey { get; }
    public void Execute(Dialog dialog, World world, EventBag eventBag);
}

