using ConsoleRoguelike.GameRules.Characters.Conversations;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters.Conversations.Choices;

/// <summary>
/// Renting a bed is an action of the player who chose it, as a choice doesn't know who that is.
/// </summary>
public class RestConversationChoice : ConversationChoice
{
    public RestConversationChoice()
    {

    }

    public bool ChangesWorld => false;

    public void Execute(Dialog dialog, World world, EventBag eventBag)
    {

    }
}
