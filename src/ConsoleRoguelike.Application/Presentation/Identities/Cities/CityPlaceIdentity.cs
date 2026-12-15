namespace ConsoleRoguelike.Application.Presentation.Identities.Cities;

public class CityPlaceIdentity
{
    private readonly string _textKey;

    public string Text => GameTexts.Instance.Get(_textKey);

    public CityPlaceIdentity(string textKey)
    {
        _textKey = textKey ?? throw new ArgumentNullException(nameof(textKey));
    }
}
