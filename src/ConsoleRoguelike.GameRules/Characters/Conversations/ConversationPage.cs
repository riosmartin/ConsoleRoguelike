


namespace ConsoleRoguelike.GameRules.Characters.Conversations;

public class ConversationPage
{
    public string TextKey { get; }
    public List<ConversationChoice> Choices { get; }

    public ConversationPage(string textKey, List<ConversationChoice> choices)
    {
        TextKey = textKey ?? throw new ArgumentNullException(nameof(textKey));
        Choices = choices ?? throw new ArgumentNullException(nameof(choices));
    }
}

