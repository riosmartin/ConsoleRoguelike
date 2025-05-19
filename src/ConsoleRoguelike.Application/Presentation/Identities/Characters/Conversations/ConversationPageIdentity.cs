namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Conversations;

public class ConversationPageIdentity
{
    public string Text { get; private set; }

    public ConversationPageIdentity(string text)
    {
        Text = text ?? throw new ArgumentNullException(nameof(text));
    }
}