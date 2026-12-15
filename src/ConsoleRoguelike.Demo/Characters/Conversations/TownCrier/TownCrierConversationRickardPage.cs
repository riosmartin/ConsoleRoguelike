using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.TownCrier;

public class TownCrierConversationRickardPage : ConversationPage
{
    private static readonly List<ConversationChoice> _choices = new List<ConversationChoice>()
    {
        new TownCrierBackToEquipmentChoice(),
        new TownCrierBackChoice(),
    };
    public TownCrierConversationRickardPage() : base(_choices)
    {

    }
}
