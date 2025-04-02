using ConsoleRoguelike.Application.Utils;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Items;

public class ItemCategoryIdentity
{
    public string Name { get; private set; }
    public char Symbol { get; private set; }
    [JsonConverter(typeof(ColorJsonConverter))]
    public Color SymbolColor { get; private set; }

    public ItemCategoryIdentity(string name, char symbol, Color symbolColor)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Symbol = symbol;
        SymbolColor = symbolColor;
    }

    public string GetSymbolString()
    {
        return $"[c:r f:{SymbolColor.GetColorString()}]{Symbol}[c:u]";
    }
}