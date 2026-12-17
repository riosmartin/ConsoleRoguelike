using ConsoleRoguelike.GameRules.Characters.Conversations;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters.Conversations.Choices;

/// <summary>
/// Opening the stash is up to the screens, as trading.
/// </summary>
public class StashConversationChoice : ConversationChoice
{
    public StashConversationChoice()
    {

    }

    public bool ChangesWorld => false;

    public void Execute(Dialog dialog, World world, EventBag eventBag)
    {

    }
}
