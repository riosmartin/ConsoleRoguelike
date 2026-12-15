using ConsoleRoguelike.Demo.Inhabitants.Banking;
using ConsoleRoguelike.Demo.Inhabitants.MapBoards;
using ConsoleRoguelike.Demo.Inhabitants.Signposts;
using ConsoleRoguelike.Demo.Worlds.MapBuilding.Ogmo;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Maps.MapObjects;
using ConsoleRoguelike.GameRules.Worlds;
using Newtonsoft.Json;
using System.Reflection;

namespace ConsoleRoguelike.Demo.Worlds.MapBuilding;

public class MapLoader
{
    public TileMap LoadMap(string path, World world)
    {
        OgmoLevel ogmoLevel = LoadLevel(path);
        OgmoLayer tilesLayer = ogmoLevel.Layers.Single(x => x.Name == OgmoConstants.TilesLayerName);
        OgmoLayer tileInhabitantsLayer = ogmoLevel.Layers.Single(x => x.Name == OgmoConstants.TileInhabitantsLayerName);
        Tile[,] tiles = LoadTiles(tilesLayer);
        TileMap tileMap = new TileMap(tiles);
        List<BaseMapObject<TileInhabitant>> inhabitants = LoadInhabitants(tileInhabitantsLayer, world);
        foreach(BaseMapObject<TileInhabitant> inhabitant in inhabitants)
        {
            tileMap.AddInhabitant(inhabitant.Object, inhabitant.Position);
        }
        return tileMap;
    }

    private List<BaseMapObject<TileInhabitant>> LoadInhabitants(OgmoLayer tileInhabitantsLayer, World world)
    {
        Assembly demoAssembly = AppDomain.CurrentDomain.GetAssemblies().Single(assembly => assembly.GetName().Name == "ConsoleRoguelike.Demo");
        List<BaseMapObject<TileInhabitant>> inhabitants = new List<BaseMapObject<TileInhabitant>>();
        IEnumerable<OgmoEntity> humanoidEntities = tileInhabitantsLayer.Entities.Where(x => x.Name == "Humanoid");
        IEnumerable<OgmoEntity> signpostEntities = tileInhabitantsLayer.Entities.Where(x => x.Name == "Signpost");
        IEnumerable<OgmoEntity> mapBoardEntities = tileInhabitantsLayer.Entities.Where(x => x.Name == "MapBoard");
        IEnumerable<OgmoEntity> bankVaultEntities = tileInhabitantsLayer.Entities.Where(x => x.Name == "BankVault");

        foreach (OgmoEntity humanoidEntity in humanoidEntities)
        {
            string name = humanoidEntity.Values["Name"];
            Guid id = GenerateGuid(humanoidEntity.Values["Id"]);
            Type type = demoAssembly.GetTypes().SingleOrDefault(type => type.Name == humanoidEntity.Values["HumanoidType"]);
            Point position = new Point(humanoidEntity.X / 8, humanoidEntity.Y / 16);
            Humanoid humanoid = world.Properties.HumanoidBlueprints[type].Create(id, name, world);
            inhabitants.Add(new BaseMapObject<TileInhabitant>(position, humanoid));
        }

        foreach (OgmoEntity signpostEntity in signpostEntities)
        {
            SignpostMessage signpostMessage = Enum.Parse<SignpostMessage>(signpostEntity.Values["SignpostMessage"]); 
            Guid id = GenerateGuid(signpostEntity.Values["Id"]);
            Point position = new Point(signpostEntity.X / 8, signpostEntity.Y / 16);
            Signpost signPost = new Signpost(id, signpostMessage);

            inhabitants.Add(new BaseMapObject<TileInhabitant>(position, signPost));
        }

        foreach (OgmoEntity mapBoardEntity in mapBoardEntities)
        {
            Guid id = GenerateGuid(mapBoardEntity.Values["Id"]);
            Point position = new Point(mapBoardEntity.X / 8, mapBoardEntity.Y / 16);
            MapBoard mapBoard = new MapBoard(id);

            inhabitants.Add(new BaseMapObject<TileInhabitant>(position, mapBoard));
        }

        foreach (OgmoEntity bankVaultEntity in bankVaultEntities)
        {
            Guid id = GenerateGuid(bankVaultEntity.Values["Id"]);
            Point position = new Point(bankVaultEntity.X / 8, bankVaultEntity.Y / 16);
            BankVault bankVault = new BankVault(id);

            inhabitants.Add(new BaseMapObject<TileInhabitant>(position, bankVault));
        }

        return inhabitants;
    }

    private Guid GenerateGuid(string guid)
    {
        if (string.IsNullOrEmpty(guid))
            return Guid.NewGuid();
        return new Guid(guid);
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