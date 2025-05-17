



namespace ConsoleRoguelike.GameRules.Characters.Conversations;

public class ConversationPage
{
    public string PageKey { get; }
    public string TextKey { get; }
    public List<ConversationChoice> Choices { get; }

    public ConversationPage(string pageKey, string textKey, List<ConversationChoice> choices)
    {
        PageKey = pageKey ?? throw new ArgumentNullException(nameof(pageKey));
        TextKey = textKey ?? throw new ArgumentNullException(nameof(textKey));
        Choices = choices ?? throw new ArgumentNullException(nameof(choices));
    }
}

