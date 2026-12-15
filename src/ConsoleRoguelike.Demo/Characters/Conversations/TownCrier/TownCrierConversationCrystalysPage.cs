using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.TownCrier;

public class TownCrierConversationCrystalysPage : ConversationPage
{
    private static readonly List<ConversationChoice> _choices = new List<ConversationChoice>()
    {
        new TownCrierBackToFoodAndLodgingChoice(),
        new TownCrierBackChoice(),
    };
    public TownCrierConversationCrystalysPage() : base(_choices)
    {

    }
}
