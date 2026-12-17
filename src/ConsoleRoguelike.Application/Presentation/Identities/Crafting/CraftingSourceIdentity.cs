using ConsoleRoguelike.Application.Utils;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Crafting;

public class CraftingSourceIdentity
{
    private readonly string _nameKey;
    private readonly string _providersKey;

    public string Name => GameTexts.Instance.Get(_nameKey);

    /// <summary>
    /// What gives it, for when it's missing.
    /// </summary>
    public string Providers => GameTexts.Instance.Get(_providersKey);
    public char Symbol { get; private set; }
    [JsonConverter(typeof(ColorJsonConverter))]
    public Color Color { get; private set; }

    public CraftingSourceIdentity(string nameKey, string providersKey, char symbol, Color color)
    {
        _nameKey = nameKey ?? throw new ArgumentNullException(nameof(nameKey));
        _providersKey = providersKey ?? throw new ArgumentNullException(nameof(providersKey));
        Symbol = symbol;
        Color = color;
    }

    public string GetColoredSymbolString()
    {
        return StringParsing.SetColor(Color, $"{Symbol}");
    }
}
