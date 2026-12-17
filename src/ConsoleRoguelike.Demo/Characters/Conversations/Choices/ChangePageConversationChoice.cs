using ConsoleRoguelike.GameRules.Characters.Conversations;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters.Conversations.Choices;

public class ChangePageConversationChoice : ConversationChoice
{
    public ConversationPage NextPage { get; }

    public ChangePageConversationChoice(ConversationPage nextPage)
    {
        NextPage = nextPage ?? throw new ArgumentNullException(nameof(nextPage));
    }

    public bool ChangesWorld => false;

    public void Execute(Dialog dialog, World world, EventBag eventBag)
    {
        dialog.SetPage(NextPage, eventBag);
    }
}

