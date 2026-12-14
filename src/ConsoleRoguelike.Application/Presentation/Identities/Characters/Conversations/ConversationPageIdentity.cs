namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Conversations;

public class ConversationPageIdentity
{
    public string TextKey { get; }
    public string Text => GameTexts.Instance.Get(TextKey);

    public ConversationPageIdentity(string textKey)
    {
        TextKey = textKey ?? throw new ArgumentNullException(nameof(textKey));
    }
}
