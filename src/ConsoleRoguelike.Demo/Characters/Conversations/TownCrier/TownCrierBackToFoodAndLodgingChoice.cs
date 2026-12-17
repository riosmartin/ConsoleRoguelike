using ConsoleRoguelike.GameRules.Characters.Conversations;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters.Conversations.TownCrier;

/// <summary>
/// It creates the page when it is chosen: pages that refer to each other in their static lists can't be initialized.
/// </summary>
public class TownCrierBackToFoodAndLodgingChoice : ConversationChoice
{
    public TownCrierBackToFoodAndLodgingChoice()
    {

    }

    public bool ChangesWorld => false;

    public void Execute(Dialog dialog, World world, EventBag eventBag)
    {
        dialog.SetPage(new TownCrierConversationFoodAndLodgingPage(), eventBag);
    }
}
