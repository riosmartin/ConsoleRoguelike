namespace ConsoleRoguelike.Application.Presentation.Identities.Items;

public class ItemCategoryIdentity
{
    public string Name { get; private set; }
    public char Symbol { get; private set; }

    public ItemCategoryIdentity(string name, char symbol)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Symbol = symbol;
    }

    public string GetSymbolString()
    {
        return $"{Symbol}";
    }
}