using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.TownCrier;

public class TownCrierConversationIlvanaPage : ConversationPage
{
    private static readonly List<ConversationChoice> _choices = new List<ConversationChoice>()
    {
        new TownCrierBackToMagicChoice(),
        new TownCrierBackChoice(),
    };
    public TownCrierConversationIlvanaPage() : base(_choices)
    {

    }
}
