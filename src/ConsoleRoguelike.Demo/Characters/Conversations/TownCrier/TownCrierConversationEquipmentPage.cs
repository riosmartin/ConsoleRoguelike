using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.TownCrier;

public class TownCrierConversationEquipmentPage : ConversationPage
{
    private static readonly List<ConversationChoice> _choices = new List<ConversationChoice>()
    {
        new TownCrierRickardChoice(new TownCrierConversationRickardPage()),
        new TownCrierVoldoChoice(new TownCrierConversationVoldoPage()),
        new TownCrierBobChoice(new TownCrierConversationBobPage()),
        new TownCrierBackChoice(),
    };
    public TownCrierConversationEquipmentPage() : base(_choices)
    {

    }
}
