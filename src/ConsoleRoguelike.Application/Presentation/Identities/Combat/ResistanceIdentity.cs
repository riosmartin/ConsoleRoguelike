namespace ConsoleRoguelike.Application.Presentation.Identities.Combat;

public class ResistanceIdentity
{
    private readonly string _nameKey;
    private readonly string _fullNameKey;

    public string Name => GameTexts.Instance.Get(_nameKey);
    public string FullName => GameTexts.Instance.Get(_fullNameKey);

    public ResistanceIdentity(string nameKey, string fullNameKey)
    {
        _nameKey = nameKey ?? throw new ArgumentNullException(nameof(nameKey));
        _fullNameKey = fullNameKey ?? throw new ArgumentNullException(nameof(fullNameKey));
    }
}