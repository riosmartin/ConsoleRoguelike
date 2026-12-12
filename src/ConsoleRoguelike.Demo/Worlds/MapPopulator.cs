using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Characters.AI;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Blueprints;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;
using RandomNameGeneratorLibrary;

namespace ConsoleRoguelike.Demo.Worlds;

/// <summary>
/// Places the NPCs of each kind of map in random tiles that can be reached from the rest of the map, away from where the player arrives.
/// The maps must already be connected with each other.
/// </summary>
public class MapPopulator
{
    private const int MinArrivalDistance = 10;
    private const int MinPreyDistance = 12;
    private const int GuardCount = 10;

    private readonly World _world;
    private readonly Random _random;
    private readonly PersonNameGenerator _nameGenerator;

    public MapPopulator(World world, Random random)
    {
        _world = world ?? throw new ArgumentNullException(nameof(world));
        _random = random ?? throw new ArgumentNullException(nameof(random));
        _nameGenerator = new PersonNameGenerator(random);
    }

    /// <summary>
    /// The city and its castle only have guards.
    /// </summary>
    public void PopulateWithGuards(TileMap map)
    {
        List<Point> positions = GetSpawnPositions(map);

        PlaceHumanoids(typeof(Guard), GuardCount, map, positions);
    }

    public void PopulateForest(TileMap forest)
    {
        List<Point> positions = GetSpawnPositions(forest);

        List<Point> wolfPositions = PlaceCreatures(typeof(Wolf), GetRandomCount(4, 6), forest, positions);
        PlaceHumanoids(typeof(Bandit), GetRandomCount(1, 2), forest, positions);
        PlaceCreatures(typeof(Bunny), GetRandomCount(4, 6), forest, positions.Where(x => wolfPositions.All(wolf => wolf.Distance(x) >= MinPreyDistance)).ToList());
    }

    public void PopulateCavern(TileMap cavern)
    {
        List<Point> positions = GetSpawnPositions(cavern);

        PlaceCreatures(typeof(GiantRat), GetRandomCount(7, 12), cavern, positions);
        PlaceCreatures(typeof(Wolf), GetRandomCount(2, 3), cavern, positions);
    }

    private int GetRandomCount(int min, int max)
    {
        return _random.Next(min, max + 1);
    }

    private void PlaceHumanoids(Type humanoidType, int count, TileMap map, List<Point> positions)
    {
        for (int i = 0; i < count; i++)
        {
            Place(_world.Properties.HumanoidBlueprints[humanoidType].Create(Guid.NewGuid(), _nameGenerator.GenerateRandomFirstName(), _world), map, positions);
        }
    }

    private List<Point> PlaceCreatures(Type creatureType, int count, TileMap map, List<Point> positions)
    {
        CreatureBlueprint blueprint = new CreatureBlueprint(creatureType);
        return Enumerable.Range(0, count).Select(_ => Place(blueprint.Create(Guid.NewGuid(), _world), map, positions)).ToList();
    }

    private Point Place(Character character, TileMap map, List<Point> positions)
    {
        if (!positions.Any())
            throw new Exception("There isn't any valid position left to place a character");

        Point position = positions[_random.Next(positions.Count)];
        positions.Remove(position);
        map.AddInhabitant(character, position);

        return position;
    }

    private static List<Point> GetSpawnPositions(TileMap map)
    {
        List<Point> arrivalPositions = map.Transitions.Keys.Concat(map.Inhabitants.Values.Where(x => x.Object is PlayerCharacter).Select(x => x.Position)).ToList();

        return GetLargestRegion(map).Where(x => !map.IsOccupied(x)
                                                && map.GetTile(x) is not (Tile.Door or Tile.WoodenDoor)
                                                && GetConnectedBorderDistance(x, map) >= MinArrivalDistance
                                                && arrivalPositions.All(arrival => arrival.Distance(x) >= MinArrivalDistance))
                                    .ToList();
    }

    //Some maps have small closed areas, where the characters would be trapped.
    private static List<Point> GetLargestRegion(TileMap map)
    {
        HashSet<Point> visitedPositions = new HashSet<Point>();
        List<Point> largestRegion = new List<Point>();

        foreach (Point position in new Rectangle(0, 0, map.Width, map.Height).Positions())
        {
            if (!map.IsWalkable(position) || map.IsOccupied(position) || visitedPositions.Contains(position))
                continue;

            List<Point> region = new WalkingDistances(map, new[] { position }, int.MaxValue).Positions.ToList();
            visitedPositions.UnionWith(region);

            if (region.Count > largestRegion.Count)
                largestRegion = region;
        }

        return largestRegion;
    }

    /// <summary>
    /// The distance to the nearest border by which the player can enter the map.
    /// </summary>
    private static int GetConnectedBorderDistance(Point position, TileMap map)
    {
        return map.BorderingMaps.Keys.Select(x => x switch
        {
            MapBorder.North => position.Y,
            MapBorder.East => map.Width - 1 - position.X,
            MapBorder.South => map.Height - 1 - position.Y,
            MapBorder.West => position.X,
            _ => throw new Exception("Invalid map border detected"),
        }).DefaultIfEmpty(int.MaxValue).Min();
    }
}
