using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Maps;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Maps;

public class TileInhabitantIdentity
{
    private readonly string _nameKey;

    public string Name => GameTexts.Instance.Get(_nameKey);
    [JsonConverter(typeof(ColorJsonConverter))]
    public Color Color { get; private set; }
    public char Symbol { get; private set; }
    private ColoredGlyph Glyph;
    private ColoredGlyph ExploredGlyph;

    public TileInhabitantIdentity(string nameKey, Color color, char symbol)
    {
        _nameKey = nameKey ?? throw new ArgumentNullException(nameof(nameKey));
        Color = color;
        Symbol = symbol;
    }

    /// <summary>
    /// The kind of inhabitant followed by its own name, if it is a character that has one. A headstone tells whose it is.
    /// </summary>
    public string GetFullName(TileInhabitant inhabitant)
    {
        if (inhabitant is Headstone headstone)
            return GameTexts.Instance.Get("inhabitant-headstone-of", ("headstone", Name), ("player", headstone.Player.Name));

        return inhabitant is Character character && character.Name.Length > 0
            ? GameTexts.Instance.Get("inhabitant-with-name", ("inhabitant", Name), ("name", character.Name))
            : Name;
    }

    /// <summary>
    /// The kind of inhabitant, to be used in a sentence.
    /// </summary>
    public LocalizedName GetLocalizedName()
    {
        return new LocalizedName(Name, GameTexts.Instance.GetGender(_nameKey), Name[0]);
    }

    /// <summary>
    /// The <see cref="GetFullName"/> of an inhabitant, to be used in a sentence.
    /// </summary>
    public LocalizedName GetLocalizedFullName(TileInhabitant inhabitant)
    {
        return GetLocalizedName() with { Text = GetFullName(inhabitant) };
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