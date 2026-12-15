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
    public bool IsAnimated => _frames is not null && _frames.Length > 0;

    /// <param name="frames">The symbols it changes between while it is in sight. An explored tile keeps its <see cref="Symbol"/>.</param>
    public TileIdentity(string nameKey, Color color, char symbol, char[] frames = null)
    {
        _nameKey = nameKey ?? throw new ArgumentNullException(nameof(nameKey));
        Color = color;
        Symbol = symbol;
        _frames = frames;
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
        return IsAnimated ? new ColoredGlyph(Color, Color.Transparent, _frames[frame % _frames.Length]) : GetGlyph();
    }

    public ColoredGlyph GetExploredGlyph()
    {
        return new ColoredGlyph(Color.GetExploredColor(), Color.Black, Symbol);
    }
}