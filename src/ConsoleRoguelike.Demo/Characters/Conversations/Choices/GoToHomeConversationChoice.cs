using ConsoleRoguelike.GameRules.Characters.Conversations;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters.Conversations.Choices;

public class GoToHomeConversationChoice : ConversationChoice
{
    public GoToHomeConversationChoice()
    {

    }

    public bool ChangesWorld => false;

    public void Execute(Dialog dialog, World world, EventBag eventBag)
    {
        dialog.SetPage(dialog.GetHomePage(), eventBag);
    }
}

