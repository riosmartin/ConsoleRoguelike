namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Conversations;

public class ConversationChoiceIdentity
{
    public string TextKey { get; }
    public string Text => GameTexts.Instance.Get(TextKey);

    public ConversationChoiceIdentity(string textKey)
    {
        TextKey = textKey ?? throw new ArgumentNullException(nameof(textKey));
    }
}
