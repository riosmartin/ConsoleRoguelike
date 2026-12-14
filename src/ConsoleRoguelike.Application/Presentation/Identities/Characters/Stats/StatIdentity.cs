namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Stats;

public class StatIdentity
{
    private readonly string _nameKey;
    private readonly string _descriptionKey;

    public string Name => GameTexts.Instance.Get(_nameKey);
    public string Description => _descriptionKey is null ? string.Empty : GameTexts.Instance.Get(_descriptionKey);

    /// <param name="descriptionKey">Optional: a stat without it has an empty description.</param>
    public StatIdentity(string nameKey, string descriptionKey = null)
    {
        _nameKey = nameKey ?? throw new ArgumentNullException(nameof(nameKey));
        _descriptionKey = descriptionKey;
    }
}