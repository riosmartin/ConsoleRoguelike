using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.TownCrier;

public class TownCrierConversationFoodAndLodgingPage : ConversationPage
{
    private static readonly List<ConversationChoice> _choices = new List<ConversationChoice>()
    {
        new TownCrierCrystalysChoice(new TownCrierConversationCrystalysPage()),
        new TownCrierMarlaChoice(new TownCrierConversationMarlaPage()),
        new TownCrierBackChoice(),
    };
    public TownCrierConversationFoodAndLodgingPage() : base(_choices)
    {

    }
}
