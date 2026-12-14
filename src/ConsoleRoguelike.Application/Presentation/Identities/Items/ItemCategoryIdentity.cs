namespace ConsoleRoguelike.Application.Presentation.Identities.Items;

public class ItemCategoryIdentity
{
    private readonly string _nameKey;

    public string Name => GameTexts.Instance.Get(_nameKey);
    public char Symbol { get; private set; }

    public ItemCategoryIdentity(string nameKey, char symbol)
    {
        _nameKey = nameKey ?? throw new ArgumentNullException(nameof(nameKey));
        Symbol = symbol;
    }

    public string GetSymbolString()
    {
        return $"{Symbol}";
    }
}