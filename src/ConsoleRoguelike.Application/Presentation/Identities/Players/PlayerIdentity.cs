using ConsoleRoguelike.Application.Utils;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Players;

/// <summary>
/// How players are told apart: one colour per player slot (the order they joined), and the marker drawn on the top right of
/// a disconnected player's glyph.
/// </summary>
public class PlayerIdentity
{
    [JsonConverter(typeof(ColorListJsonConverter))]
    public List<Color> Colors { get; private set; }
    public char AwayMarkerSymbol { get; private set; }
    [JsonConverter(typeof(ColorJsonConverter))]
    public Color AwayMarkerColor { get; private set; }

    public PlayerIdentity(List<Color> colors, char awayMarkerSymbol, Color awayMarkerColor)
    {
        Colors = colors ?? throw new ArgumentNullException(nameof(colors));
        AwayMarkerSymbol = awayMarkerSymbol;
        AwayMarkerColor = awayMarkerColor;
    }
}
