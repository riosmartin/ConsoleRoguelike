namespace ConsoleRoguelike.Application.Presentation.Identities.Crafting;

public class RecipeIdentity
{
    private readonly string _nameKey;
    private readonly string _descriptionKey;

    //A recipe usually takes the texts of what it makes, whose names depend on the amount.
    public string Name => GameTexts.Instance.Get(_nameKey, ("count", 1));
    public string Description => GameTexts.Instance.Get(_descriptionKey);

    public RecipeIdentity(string nameKey, string descriptionKey)
    {
        _nameKey = nameKey ?? throw new ArgumentNullException(nameof(nameKey));
        _descriptionKey = descriptionKey ?? throw new ArgumentNullException(nameof(descriptionKey));
    }
}
