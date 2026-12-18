using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Demo.Characters.Conversations.GeneralTrader;

public class GeneralTraderStoryChoice : ChangePageConversationChoice
{
    public GeneralTraderStoryChoice(ConversationPage nextPage) : base(nextPage)
    {
    }
}
