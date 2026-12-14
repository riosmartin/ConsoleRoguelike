namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Attributes;

public class CharacterAttributeIdentity
{
    private readonly string _nameKey;
    private readonly string _descriptionKey;

    public string Name => GameTexts.Instance.Get(_nameKey);
    public string Description => GameTexts.Instance.Get(_descriptionKey);

    public CharacterAttributeIdentity(string nameKey, string descriptionKey)
    {
        _nameKey = nameKey ?? throw new ArgumentNullException(nameof(nameKey));
        _descriptionKey = descriptionKey ?? throw new ArgumentNullException(nameof(descriptionKey));
    }
}