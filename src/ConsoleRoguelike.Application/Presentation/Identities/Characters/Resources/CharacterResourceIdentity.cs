using ConsoleRoguelike.Application.Utils;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;

public class CharacterResourceIdentity
{
    public string Name { get; private set; }
    public char Symbol { get; private set; }
    [JsonConverter(typeof(ColorJsonConverter))]
    public Color Color { get; private set; }

    public CharacterResourceIdentity(string name, char symbol, Color color)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Symbol = symbol;
        Color = color;
    }

    public string GetColoredSymbolString()
    {
        return StringParsing.SetColor(Color, $"{Symbol}");
    }

}