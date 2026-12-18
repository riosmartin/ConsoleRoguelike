using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.TownCrier;

public class TownCrierBobChoice : ChangePageConversationChoice
{
    public TownCrierBobChoice(ConversationPage nextPage) : base(nextPage)
    {
    }
}
