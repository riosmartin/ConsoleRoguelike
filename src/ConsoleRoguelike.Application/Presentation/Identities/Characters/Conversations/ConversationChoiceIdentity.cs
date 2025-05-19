namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Conversations;

public class ConversationChoiceIdentity
{
    public string Text { get; private set; }

    public ConversationChoiceIdentity(string text)
    {
        Text = text ?? throw new ArgumentNullException(nameof(text));
    }
}