using ConsoleRoguelike.Application.Utils;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Maps;

public class TileIdentity
{
    public string Name { get; private set; }
    [JsonConverter(typeof(ColorJsonConverter))]
    public Color Color { get; private set; }
    public char Symbol { get; private set; }

    public TileIdentity(string name, Color color, char symbol)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Color = color;
        Symbol = symbol;
    }

    public ColoredGlyph GetGlyph()
    {
        return new ColoredGlyph(Color, Color.Transparent, Symbol);
    }

    public ColoredGlyph GetExploredGlyph()
    {
        return new ColoredGlyph(Color.GetExploredColor(), Color.Black, Symbol);
    }
}