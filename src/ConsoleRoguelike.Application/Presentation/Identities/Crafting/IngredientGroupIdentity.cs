namespace ConsoleRoguelike.Application.Presentation.Identities.Crafting;

public class IngredientGroupIdentity
{
    private readonly string _nameKey;

    public string Name => GameTexts.Instance.Get(_nameKey);

    public IngredientGroupIdentity(string nameKey)
    {
        _nameKey = nameKey ?? throw new ArgumentNullException(nameof(nameKey));
    }
}
