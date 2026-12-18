using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.TownCrier;

public class TownCrierConversationBobPage : ConversationPage
{
    private static readonly List<ConversationChoice> _choices = new List<ConversationChoice>
    {
        new TownCrierBackToEquipmentChoice(),
        new TownCrierBackChoice(),
    };

    public TownCrierConversationBobPage() : base(_choices)
    {
    }
}
