using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Maps.MapObjects;
using System.Reflection;

namespace ConsoleRoguelike.Utils;

public class TileMapParser
{
    public TileMap ParseFile(string fileName, int width, int height)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var resourceName = $"ConsoleRoguelike.Files.{fileName}";

        using Stream stream = assembly.GetManifestResourceStream(resourceName);
        using StreamReader reader = new StreamReader(stream);
       
        string mapString = reader.ReadToEnd();
        string[] rows = mapString.Split("\r\n");

        Tile[,] tiles = new Tile[width, height];

        for (int col = 0; col < width; col++)
        {
            for (int row = 0; row < height; row++)
            {
                tiles[col, row] = TileFromCharacter(rows[row][col]);
            }   
        }

        return new TileMap(tiles, new List<MapObject<TileInhabitant>>(), new List<MapObject<Item>>());
    }

    private Tile TileFromCharacter(char character)
    {
        return character switch
        {
            '.' => Tile.Grass,
            '/' => Tile.StoneFloor,
            '#' => Tile.Wall,
            _ => throw new Exception($"Tile character {character} not recognized."),
        };
    }
}