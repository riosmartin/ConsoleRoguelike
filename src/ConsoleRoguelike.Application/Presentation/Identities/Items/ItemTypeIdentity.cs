using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Items;

public class ItemTypeIdentity
{
    public string Name { get; private set; }
    public char Symbol { get; private set; }
    [JsonConverter(typeof(ColorJsonConverter))]
    public Color SymbolColor { get; private set; }

    public ItemTypeIdentity(string name, char symbol, Color symbolColor)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Symbol = symbol;
        SymbolColor = symbolColor;
    }
}