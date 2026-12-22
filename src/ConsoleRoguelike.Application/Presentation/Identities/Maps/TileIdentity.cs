using ConsoleRoguelike.Application.Utils;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Maps;

public class TileIdentity
{
    private readonly string _nameKey;
    private readonly char[] _frames;

    public string Name => GameTexts.Instance.Get(_nameKey);
    [JsonConverter(typeof(ColorJsonConverter))]
    public Color Color { get; private set; }
    public char Symbol { get; private set; }
    [JsonConverter(typeof(ColorListJsonConverter))]
    public List<Color> FrameColors { get; private set; }
    public bool IsAnimated => _frames is { Length: > 0 } || FrameColors is { Count: > 0 };

    /// <param name="frames">The symbols it changes between while it is in sight. An explored tile keeps its <see cref="Symbol"/>.</param>
    public TileIdentity(string nameKey, Color color, char symbol, char[] frames = null, List<Color> frameColors = null)
    {
        _nameKey = nameKey ?? throw new ArgumentNullException(nameof(nameKey));
        Color = color;
        Symbol = symbol;
        _frames = frames;
        FrameColors = frameColors;
    }

    public ColoredGlyph GetGlyph()
    {
        return new ColoredGlyph(Color, Color.Transparent, Symbol);
    }

    /// <summary>
    /// The glyph at that frame of the animation, which repeats. A tile that isn't animated always has the same one.
    /// </summary>
    public ColoredGlyph GetGlyph(int frame)
    {
        Color color = FrameColors is { Count: > 0 } ? FrameColors[frame % FrameColors.Count] : Color;
        char symbol = _frames is { Length: > 0 } ? _frames[frame % _frames.Length] : Symbol;
        return new ColoredGlyph(color, Color.Transparent, symbol);
    }

    public ColoredGlyph GetExploredGlyph()
    {
        return new ColoredGlyph(Color.GetExploredColor(), Color.Black, Symbol);
    }
}
