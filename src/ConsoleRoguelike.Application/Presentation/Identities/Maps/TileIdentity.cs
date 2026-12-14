using ConsoleRoguelike.Application.Utils;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Maps;

public class TileIdentity
{
    private readonly string _nameKey;

    public string Name => GameTexts.Instance.Get(_nameKey);
    [JsonConverter(typeof(ColorJsonConverter))]
    public Color Color { get; private set; }
    public char Symbol { get; private set; }

    public TileIdentity(string nameKey, Color color, char symbol)
    {
        _nameKey = nameKey ?? throw new ArgumentNullException(nameof(nameKey));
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