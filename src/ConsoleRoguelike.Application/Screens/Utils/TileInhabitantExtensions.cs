using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.Application.Screens.Utils;

public static class TileInhabitantExtensions
{
    private readonly static ColoredGlyph _heroGlyph = new ColoredGlyph(Color.AnsiWhiteBright, Color.Transparent, 64);
    private readonly static ColoredGlyph _citizenGlyph = new ColoredGlyph(Color.AnsiBlueBright, Color.Transparent, 64);
    private readonly static ColoredGlyph _banditGlyph = new ColoredGlyph(Color.AnsiRedBright, Color.Transparent, 64);

    public static ColoredGlyph GetGlyph(this TileInhabitant inhabitant)
    {
        if (inhabitant is Hero)
            return _heroGlyph;
        if (inhabitant is Citizen)
            return _citizenGlyph;
        if (inhabitant is Bandit)
            return _banditGlyph;

        throw new Exception($"Glyph for Character {inhabitant.GetType()} could not be found");
    }
}