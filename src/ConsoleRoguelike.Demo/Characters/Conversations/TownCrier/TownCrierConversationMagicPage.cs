using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.TownCrier;

public class TownCrierConversationMagicPage : ConversationPage
{
    private static readonly List<ConversationChoice> _choices = new List<ConversationChoice>()
    {
        new TownCrierIlvanaChoice(new TownCrierConversationIlvanaPage()),
        new TownCrierArboloChoice(new TownCrierConversationArboloPage()),
        new TownCrierBackChoice(),
    };
    public TownCrierConversationMagicPage() : base(_choices)
    {

    }
}
