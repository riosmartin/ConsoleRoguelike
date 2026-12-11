using ConsoleRoguelike.Application.Utils;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Maps;

public class TileInhabitantIdentity
{
    public string Name { get; private set; }
    [JsonConverter(typeof(ColorJsonConverter))]
    public Color Color { get; private set; }
    public char Symbol { get; private set; }
    private ColoredGlyph Glyph;
    private ColoredGlyph ExploredGlyph;

    public TileInhabitantIdentity(string name, Color color, char symbol)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        Color = color;
        Symbol = symbol;
    }

    public ColoredGlyph GetGlyph()
    {
        Glyph ??= new ColoredGlyph(Color, Color.Transparent, Symbol);
        return Glyph;
    }

    public ColoredGlyph GetExploredGlyph()
    {
        ExploredGlyph ??= new ColoredGlyph(Color.GetExploredColor(), Color.Black, Symbol);
        return ExploredGlyph;
    }
}