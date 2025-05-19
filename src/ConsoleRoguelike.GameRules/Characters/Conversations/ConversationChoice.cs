using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Conversations;

public interface ConversationChoice
{
    public void Execute(Dialog dialog, World world, EventBag eventBag);
}

