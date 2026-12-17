using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Conversations;

public interface ConversationChoice
{
    /// <summary>
    /// Whether executing it changes the world. A choice that only changes the dialog or the screen doesn't.
    /// </summary>
    public bool ChangesWorld { get; }

    public void Execute(Dialog dialog, World world, EventBag eventBag);
}

