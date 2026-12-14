namespace ConsoleRoguelike.Application.Presentation.Identities.Combat;

public class DamageTypeIdentity
{
    private readonly string _nameKey;

    public string Name => GameTexts.Instance.Get(_nameKey);

    public DamageTypeIdentity(string nameKey)
    {
        _nameKey = nameKey ?? throw new ArgumentNullException(nameof(nameKey));
    }
}