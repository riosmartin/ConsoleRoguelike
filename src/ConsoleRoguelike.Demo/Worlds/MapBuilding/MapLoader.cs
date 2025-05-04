using ConsoleRoguelike.Demo.Worlds.MapBuilding.Ogmo;
using ConsoleRoguelike.GameRules.Maps;
using Newtonsoft.Json;
using System.Reflection;

namespace ConsoleRoguelike.Demo.Worlds.MapBuilding;

public class MapLoader
{
    public TileMap LoadMap(string path)
    {
        
        OgmoLevel ogmoLevel = LoadLevel(path);
        OgmoLayer tilesLayer = ogmoLevel.Layers.Single(x => x.Name == OgmoConstants.TilesLayerName);
        Tile[,] tiles = new Tile[tilesLayer.GridCellsX, tilesLayer.GridCellsY]; 
        for (int row = 0; row < tilesLayer.GridCellsY; row++)
        {
            for (int col = 0; col < tilesLayer.GridCellsX; col++)
            {
                int tileIndex = tilesLayer.Data2D[row][col];
                if (tileIndex == -1)
                    tileIndex = 0;
                tiles[col, row] = (Tile)tileIndex;
            }
        }

        TileMap tileMap = new TileMap(tiles);

        //Add entities

        return tileMap;
    }

    private OgmoLevel LoadLevel(string path)
    {
        var assembly = Assembly.GetExecutingAssembly();
        using Stream stream = assembly.GetManifestResourceStream(path);
        using StreamReader reader = new StreamReader(stream);
        string levelString = reader.ReadToEnd();

        return JsonConvert.DeserializeObject<OgmoLevel>(levelString);
    }
}