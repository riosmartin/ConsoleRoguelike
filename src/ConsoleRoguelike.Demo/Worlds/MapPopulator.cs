using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Characters.AI;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Blueprints;
using ConsoleRoguelike.Demo.Inhabitants.Resources;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Blueprints;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items.Blueprints;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Maps.MapObjects;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;
using RandomNameGeneratorLibrary;

namespace ConsoleRoguelike.Demo.Worlds;

/// <summary>
/// Places the NPCs of each kind of map in random tiles that can be reached from the rest of the map, away from where the player arrives.
/// In the city the sentries go to their posts and the citizens to their houses, the patrols only start outdoors, and the post
/// of the town crier is where the level has it.
/// It also places mineral veins and recipe loot in the caverns.
/// The maps must already be connected with each other.
/// </summary>
public class MapPopulator
{
    private const int MinArrivalDistance = 10;
    private const int MinPreyDistance = 12;
    private const int GuardCount = 10;
    private const int CitizenCount = 15;

    private static readonly ItemBlueprint _recipeBlueprint =
        new PoolItemBlueprint(ItemPool.Recipes, 60, 100, 20, 80, null);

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
    /// Lindernix, whose places are in <see cref="Lindernix"/>.
    /// </summary>
    public void PopulateCity(TileMap city)
    {
        AssignCrierPosts(city);
        PlaceSentries(city);

        List<Point> outdoorPositions = GetSpawnPositions(city).Where(x => IsOutdoors(city.GetTile(x))).ToList();
        PlaceHumanoids(typeof(PatrolGuard), GuardCount, city, outdoorPositions);

        PlaceCitizens(city);
    }

    /// <summary>
    /// The castle's dungeon only has guards.
    /// </summary>
    public void PopulateWithGuards(TileMap map)
    {
        List<Point> positions = GetSpawnPositions(map);

        PlaceHumanoids(typeof(Guard), GuardCount, map, positions);
    }

    public void PopulateForest(TileMap forest)
    {
        forest.PopulationRules = new() { Rule(typeof(Wolf), 4, 6), Rule(typeof(Bandit), 1, 2), Rule(typeof(Bunny), 4, 6) };
        Replenish(forest);
    }

    public void PopulateCavern(TileMap cavern)
    {
        PlaceMineralVeins(cavern);
        List<Point> positions = GetSpawnPositions(cavern);
        PlaceItems(_recipeBlueprint, 1, cavern, positions);

        cavern.PopulationRules = new() { Rule(typeof(GiantRat), 7, 12), Rule(typeof(Wolf), 2, 3) };
        Replenish(cavern);
    }

    private static PopulationRule Rule(Type type, int min, int max) => new(StateTypes.GetName(type), min, max);

    public bool Replenish(TileMap map)
    {
        if (map.PopulationRules.Count == 0)
            return false;

        List<Point> positions = GetSpawnPositions(map);
        bool changed = false;
        foreach (PopulationRule rule in map.PopulationRules)
        {
            Type type = StateTypes.Resolve(rule.CharacterType);
            int existing = map.Inhabitants.Values.Select(x => x.Object).OfType<BaseCharacter>()
                .Count(x => x.NaturalHomeMap == map.Id && x.GetType() == type);
            int missing = GetRandomCount(rule.Minimum, rule.Maximum) - existing;
            List<Point> eligible = positions;
            if (type == typeof(Bunny))
            {
                List<Point> wolves = map.Inhabitants.Values.Where(x => x.Object is Wolf).Select(x => x.Position).ToList();
                eligible = positions.Where(x => wolves.All(wolf => wolf.Distance(x) >= MinPreyDistance)).ToList();
            }

            for (int i = 0; i < missing && eligible.Count > 0; i++)
            {
                BaseCharacter character = (BaseCharacter)(typeof(Humanoid).IsAssignableFrom(type)
                    ? CreateHumanoid(type, _nameGenerator.GenerateRandomMaleFirstName())
                    : new CreatureBlueprint(type).Create(Guid.NewGuid(), _world));
                character.NaturalHomeMap = map.Id;
                Point point = Place(character, map, eligible);
                if (eligible != positions)
                    positions.Remove(point);
                changed = true;
            }
        }
        return changed;
    }

    private void PlaceMineralVeins(TileMap cavern)
    {
        List<Point> positions = GetLargestRegion(cavern).Where(x => cavern.GetTile(x) == Tile.CavernFloor && !cavern.IsNextToExit(x))
            .SelectMany(x => PointExtensions.OrthogonalDirections.Select(d => x + d))
            .Where(x => x.X > 0 && x.Y > 0 && x.X < cavern.Width - 1 && x.Y < cavern.Height - 1 &&
                        cavern.GetTile(x) == Tile.CavernWall && !cavern.IsOccupied(x))
            .Distinct().OrderBy(x => _random.Next()).ToList();

        int count = Math.Min(positions.Count, GetRandomCount(8, 16));
        List<Type> types = new List<Type> { typeof(CopperVein), typeof(TinVein), typeof(IronVein), typeof(CoalVein) };
        for (int i = 0; i < count; i++)
        {
            Type type;
            if (i < types.Count)
                type = types[i];
            else
            {
                int roll = _random.Next(100);
                type = roll < 25 ? typeof(CopperVein) : roll < 50 ? typeof(TinVein) : roll < 85 ? typeof(IronVein) : typeof(CoalVein);
            }

            cavern.AddInhabitant((BaseResourceNode)Activator.CreateInstance(type, Guid.NewGuid()), positions[i]);
        }
    }

    private static void AssignCrierPosts(TileMap city)
    {
        foreach (MapObject<TileInhabitant> inhabitant in city.Inhabitants.Values)
        {
            if (inhabitant.Object is TownCrier crier)
                crier.AssignPost(inhabitant.Position);
        }
    }

    private void PlaceSentries(TileMap city)
    {
        foreach (Point post in Lindernix.GuardPosts)
        {
            SentryGuard sentry = (SentryGuard)CreateHumanoid(typeof(SentryGuard), _nameGenerator.GenerateRandomMaleFirstName());
            sentry.AssignPost(post);
            city.AddInhabitant(sentry, city.GetNearestFreePosition(post));
        }
    }

    private void PlaceCitizens(TileMap city)
    {
        for (int i = 0; i < CitizenCount; i++)
        {
            Rectangle house = Lindernix.Houses[i % Lindernix.Houses.Count];
            List<Point> positions = house.Positions().Where(x => city.IsWalkable(x) && !city.IsOccupied(x) && !StrollBehavior.IsNextToADoor(x, city)).ToList();
            bool isWoman = _random.Next(2) == 0;
            string name = isWoman ? _nameGenerator.GenerateRandomFemaleFirstName() : _nameGenerator.GenerateRandomMaleFirstName();
            Citizen citizen = (Citizen)CreateHumanoid(isWoman ? typeof(FemaleCitizen) : typeof(Citizen), name);

            citizen.AssignHome(Place(citizen, city, positions));
        }
    }

    private Humanoid CreateHumanoid(Type humanoidType, string name)
    {
        return _world.Properties.HumanoidBlueprints[humanoidType].Create(Guid.NewGuid(), name, _world);
    }

    private static bool IsOutdoors(Tile tile)
    {
        return tile is Tile.StonePath or Tile.SlightRoad2 or Tile.DirtRoad or Tile.GrassFloor or Tile.Bridge;
    }

    private int GetRandomCount(int min, int max)
    {
        return _random.Next(min, max + 1);
    }

    private void PlaceHumanoids(Type humanoidType, int count, TileMap map, List<Point> positions)
    {
        for (int i = 0; i < count; i++)
        {
            //Guards and bandits, whose words are masculine in Spanish.
            Place(CreateHumanoid(humanoidType, _nameGenerator.GenerateRandomMaleFirstName()), map, positions);
        }
    }

    //Characters can stand on items, so the tiles are still free for them.
    private void PlaceItems(ItemBlueprint blueprint, int count, TileMap map, List<Point> positions)
    {
        if (!positions.Any())
            throw new Exception("There isn't any valid position left to place an item");

        for (int i = 0; i < count; i++)
        {
            map.AddItem(blueprint.Build(_world), positions[_random.Next(positions.Count)], new EventBag());
        }
    }

    private Point Place(Character character, TileMap map, List<Point> positions)
    {
        if (!positions.Any())
            throw new Exception("There isn't any valid position left to place a character");

        Point position = positions[_random.Next(positions.Count)];
        positions.Remove(position);
        ((BaseCharacter)character).BindAbilities(_world.Properties.CharacterAbilities, new EventBag());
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
