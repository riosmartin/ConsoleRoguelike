using ConsoleRoguelike.Demo.Worlds.MapBuilding.Ogmo;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Maps.MapObjects;
using ConsoleRoguelike.GameRules.Trades;
using Newtonsoft.Json;
using System.Reflection;
using System.Xml.Linq;

namespace ConsoleRoguelike.Demo.Worlds.MapBuilding;

public class MapLoader
{
    public TileMap LoadMap(string path)
    {
        
        OgmoLevel ogmoLevel = LoadLevel(path);
        OgmoLayer tilesLayer = ogmoLevel.Layers.Single(x => x.Name == OgmoConstants.TilesLayerName);
        OgmoLayer tileInhabitantsLayer = ogmoLevel.Layers.Single(x => x.Name == OgmoConstants.TileInhabitantsLayerName);
        Tile[,] tiles = LoadTiles(tilesLayer);
        TileMap tileMap = new TileMap(tiles);
        List<BaseMapObject<TileInhabitant>> inhabitants = LoadInhabitants(tileInhabitantsLayer);
        foreach(BaseMapObject<TileInhabitant> inhabitant in inhabitants)
        {
            tileMap.AddInhabitant(inhabitant.Object, inhabitant.Position);
        }
        return tileMap;
    }

    private List<BaseMapObject<TileInhabitant>> LoadInhabitants(OgmoLayer tileInhabitantsLayer)
    {
        Assembly demoAssembly = AppDomain.CurrentDomain.GetAssemblies().Single(assembly => assembly.GetName().Name.Contains("Demo"));
        List<BaseMapObject<TileInhabitant>> inhabitants = new List<BaseMapObject<TileInhabitant>>();
        List<Character> characters = new List<Character>();
        IEnumerable<OgmoEntity> tradeStandEntities = tileInhabitantsLayer.Entities.Where(x => x.Name == "TradeStand");
        IEnumerable<OgmoEntity> charactersEntities = tileInhabitantsLayer.Entities.Where(x => x.Name == "Character");

        foreach (OgmoEntity characterEntity in charactersEntities)
        {
            string name = characterEntity.Values["Name"];
            Guid id = new Guid(characterEntity.Values["Id"]);
            Type type = demoAssembly.GetTypes().SingleOrDefault(type => type.Name == characterEntity.Values["CharacterType"]);
            Point position = new Point(characterEntity.X / 8, characterEntity.Y / 16);
            Character character = Activator.CreateInstance(type, id, name) as Character;
            inhabitants.Add(new BaseMapObject<TileInhabitant>(position, character));
            characters.Add(character);
        }

        foreach (OgmoEntity tradeStandEntity in tradeStandEntities)
        {
            Type tradeStandType = demoAssembly.GetTypes().SingleOrDefault(type => type.Name == tradeStandEntity.Values["TradeStandType"]);
            Guid id = new Guid(tradeStandEntity.Values["Id"]);
            Point position = new Point(tradeStandEntity.X / 8, tradeStandEntity.Y / 16);
            ItemContainer items = new ItemContainer();
            Trader owner = characters.Single(x => x.Id == new Guid(tradeStandEntity.Values["OwnerId"])) as Trader;
            TradeStand tradeStand = Activator.CreateInstance(tradeStandType, id, items, 100, owner) as TradeStand;

            inhabitants.Add(new BaseMapObject<TileInhabitant>(position, tradeStand));
        }

        return inhabitants;
    }

    private Tile[,] LoadTiles(OgmoLayer tilesLayer)
    {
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

        return tiles;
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