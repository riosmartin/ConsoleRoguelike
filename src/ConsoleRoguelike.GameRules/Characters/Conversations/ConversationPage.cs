



namespace ConsoleRoguelike.GameRules.Characters.Conversations;

public class ConversationPage
{
    public List<ConversationChoice> Choices { get; }

    public ConversationPage(List<ConversationChoice> choices)
    {
        Choices = choices ?? throw new ArgumentNullException(nameof(choices));
    }
}

