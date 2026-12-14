using ConsoleRoguelike.Application.Utils;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;

public class CharacterResourceIdentity
{
    private readonly string _nameKey;

    public string Name => GameTexts.Instance.Get(_nameKey);
    public char Symbol { get; private set; }
    [JsonConverter(typeof(ColorJsonConverter))]
    public Color Color { get; private set; }

    public CharacterResourceIdentity(string nameKey, char symbol, Color color)
    {
        _nameKey = nameKey ?? throw new ArgumentNullException(nameof(nameKey));
        Symbol = symbol;
        Color = color;
    }

    public string GetColoredSymbolString()
    {
        return StringParsing.SetColor(Color, $"{Symbol}");
    }

}