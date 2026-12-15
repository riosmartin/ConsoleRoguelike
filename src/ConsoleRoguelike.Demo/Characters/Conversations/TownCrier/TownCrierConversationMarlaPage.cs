using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.TownCrier;

public class TownCrierConversationMarlaPage : ConversationPage
{
    private static readonly List<ConversationChoice> _choices = new List<ConversationChoice>()
    {
        new TownCrierBackToFoodAndLodgingChoice(),
        new TownCrierBackChoice(),
    };
    public TownCrierConversationMarlaPage() : base(_choices)
    {

    }
}
