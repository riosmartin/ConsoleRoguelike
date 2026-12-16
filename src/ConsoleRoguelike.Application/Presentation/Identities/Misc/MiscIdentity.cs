using ConsoleRoguelike.Application.Utils;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Misc;

public class MiscIdentity
{
    private readonly string _nameKey;
    private readonly string _descriptionKey;

    public string Name => GameTexts.Instance.Get(_nameKey);
    public string Description => GameTexts.Instance.Get(_descriptionKey);
    public char Symbol { get; private set; }
    [JsonConverter(typeof(ColorJsonConverter))]
    public Color Color { get; private set; }

    public MiscIdentity(string nameKey, string descriptionKey, char symbol, Color color)
    {
        _nameKey = nameKey ?? throw new ArgumentNullException(nameof(nameKey));
        _descriptionKey = descriptionKey ?? throw new ArgumentNullException(nameof(descriptionKey));
        Symbol = symbol;
        Color = color;
    }

    public string GetColoredSymbolString()
    {
        return StringParsing.SetColor(Color, $"{Symbol}");
    }
}