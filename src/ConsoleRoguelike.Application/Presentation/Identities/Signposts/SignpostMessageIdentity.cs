namespace ConsoleRoguelike.Application.Presentation.Identities.Signposts;

public class SignpostMessageIdentity
{
    public string Text { get; private set; }

    public SignpostMessageIdentity(string text)
    {
        Text = text ?? throw new ArgumentNullException(nameof(text));
    }

}