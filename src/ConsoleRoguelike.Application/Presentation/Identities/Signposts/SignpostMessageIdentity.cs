namespace ConsoleRoguelike.Application.Presentation.Identities.Signposts;

public class SignpostMessageIdentity
{
    private readonly string _textKey;

    public string Text => GameTexts.Instance.Get(_textKey);

    public SignpostMessageIdentity(string textKey)
    {
        _textKey = textKey ?? throw new ArgumentNullException(nameof(textKey));
    }

}