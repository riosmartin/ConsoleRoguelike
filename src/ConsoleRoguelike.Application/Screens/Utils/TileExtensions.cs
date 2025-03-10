using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.Application.Screens.Utils;

public static class TileExtensions
{
    private static ColoredGlyph _grassGlyph = new ColoredGlyph(Color.AnsiGreen, Color.Transparent, 46);
    private static ColoredGlyph _treeGlyph = new ColoredGlyph(Color.AnsiGreenBright, Color.Transparent, 157);
    private static ColoredGlyph _stoneFloorGlyph = new ColoredGlyph(Color.LightGray, Color.Transparent, 46);
    private static ColoredGlyph _wallGlyph = new ColoredGlyph(Color.DarkGray, Color.Transparent, 176);


    public static ColoredGlyph GetGlyph(this Tile tile)
    {
        return tile switch
        {
            Tile.Grass => _grassGlyph,
            Tile.Wall => _wallGlyph,
            Tile.StoneFloor => _stoneFloorGlyph,
            Tile.Tree => _treeGlyph,
            _ => throw new Exception($"Glyph for tile {tile} could not be found"),
        };
    }

    public static string GetName(this Tile tile)
    {
        return tile switch
        {
            Tile.Grass => "Grass",
            Tile.Wall => "Stone Wall",
            Tile.StoneFloor => "Stone Floor",
            Tile.Tree => "Tree",
            _ => throw new Exception($"Name for tile {tile} could not be found"),
        };
    }
}