using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Maps;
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

    /// <summary>
    /// The kind of inhabitant followed by its own name, if it is a character that has one. A headstone tells whose it is.
    /// </summary>
    public string GetFullName(TileInhabitant inhabitant)
    {
        if (inhabitant is Headstone headstone)
            return $"{Name} of {headstone.Player.Name}";

        return inhabitant is Character character && character.Name.Length > 0 ? $"{Name} {character.Name}" : Name;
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