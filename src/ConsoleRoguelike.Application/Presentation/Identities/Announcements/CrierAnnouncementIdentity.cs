namespace ConsoleRoguelike.Application.Presentation.Identities.Announcements;

public class CrierAnnouncementIdentity
{
    private readonly string _textKey;

    public string Text => GameTexts.Instance.Get(_textKey);

    public CrierAnnouncementIdentity(string textKey)
    {
        _textKey = textKey ?? throw new ArgumentNullException(nameof(textKey));
    }
}
