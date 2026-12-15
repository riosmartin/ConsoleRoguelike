using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.TownCrier;

public class TownCrierConversationHomePage : ConversationPage
{
    private static readonly List<ConversationChoice> _choices = new List<ConversationChoice>()
    {
        new TownCrierEquipmentChoice(new TownCrierConversationEquipmentPage()),
        new TownCrierMagicChoice(new TownCrierConversationMagicPage()),
        new TownCrierFoodAndLodgingChoice(new TownCrierConversationFoodAndLodgingPage()),
        new TownCrierBankChoice(new TownCrierConversationBankPage()),
        new TownCrierCastleChoice(new TownCrierConversationCastlePage()),
        new ByeConversationChoice(),
    };
    public TownCrierConversationHomePage() : base(_choices)
    {

    }
}
