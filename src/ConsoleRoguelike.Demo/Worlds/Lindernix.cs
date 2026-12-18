using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Factions;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.Demo.Characters;

namespace ConsoleRoguelike.Demo.Worlds;

/// <summary>
/// The places of Lindernix that its people use. They go with the tiles of its level.
/// </summary>
public static class Lindernix
{
    public static void ConfigurePremises(TileMap map)
    {
        map.NameId = "lindernix";
        map.HasDaylight = true;
        AddPremises<GeneralTrader>(map, CityPlace.GeneralStore, 14, 31, 1);
        AddPremises<Alchemist>(map, CityPlace.Apothecary, 47, 31, 1);
        AddPremises<MagicMerchant>(map, CityPlace.Emporium, 79, 31, 1);
        AddPremises<Jeweller>(map, CityPlace.Jewellery, 103, 31, 1);
        AddPremises<Blacksmith>(map, CityPlace.Armory, 47, 37, -1);
        AddPremises<FoodVendor>(map, CityPlace.Pantry, 79, 37, -1);
        AddPremises<Innkeeper>(map, CityPlace.Inn, 105, 37, -1, alwaysOpen: true);
        AddPremises<Banker>(map, CityPlace.Bank, 79, 50, -1);
        List<Point> interior = Houses.SelectMany(x => x.Positions()).Concat(map.Premises.SelectMany(x => x.Interior)).Distinct().ToList();
        Point[] directions = { new(1, 0), new(-1, 0), new(0, 1), new(0, -1) };
        map.LitInterior = interior.Concat(interior.SelectMany(point => directions.Select(direction => point + direction))
            .Where(point => !map.IsOutOfBounds(point) && !map.IsWalkable(point))).Distinct().ToList();
    }

    private static void AddPremises<T>(TileMap map, CityPlace place, int doorX, int doorY, int outsideDirection, bool alwaysOpen = false)
        where T : BaseTrader
    {
        var proprietor = map.Inhabitants.Values.Single(x => x.Object is T);
        List<Point> doors = new() { new(doorX, doorY), new(doorX + 1, doorY) };
        List<Point> outside = doors.Select(x => x + new Point(0, outsideDirection)).ToList();
        HashSet<Point> interior = new() { proprietor.Position };
        Queue<Point> pending = new();
        pending.Enqueue(proprietor.Position);
        Point[] directions = { new(1, 0), new(-1, 0), new(0, 1), new(0, -1) };
        while (pending.TryDequeue(out Point point))
        {
            foreach (Point next in directions.Select(x => point + x))
            {
                if (map.IsWalkable(next) && map.GetTile(next) is not (Tile.Door or Tile.WoodenDoor) && interior.Add(next))
                    pending.Enqueue(next);
            }
        }
        if (outside.Any(interior.Contains) || interior.Count > 250 || doors.Any(x => map.GetTile(x) is not (Tile.Door or Tile.WoodenDoor)))
            throw new InvalidOperationException($"Invalid premises geometry for {place}");
        map.Premises.Add(new Premises(place.ToString(), proprietor.Object.Id,
            interior.OrderBy(x => x.Y).ThenBy(x => x.X).ToList(), doors, outside, alwaysOpen));
    }

    private const int PatrolPlaceRadius = 2;
    private const int StrollPlaceRadius = 4;

    private static readonly Point _residentialStreet = new Point(20, 13);
    private static readonly Point _plaza = new Point(64, 29);
    private static readonly Point _park = new Point(106, 9);
    private static readonly Point _southStreet = new Point(60, 47);

    /// <summary>
    /// The gates of the walls and the drawbridge, two posts each.
    /// </summary>
    public static readonly IReadOnlyList<Point> GuardPosts = new List<Point>
    {
        new Point(6, 32), new Point(6, 36),     //West gate
        new Point(119, 32), new Point(119, 36), //East gate
        new Point(89, 6), new Point(94, 6),     //North gate
        new Point(60, 57), new Point(67, 57),   //South gate
        new Point(61, 21), new Point(66, 21),   //Drawbridge
    };

    /// <summary>
    /// The inside of each house.
    /// </summary>
    public static readonly IReadOnlyList<Rectangle> Houses = new List<Rectangle>
    {
        new Rectangle(new Point(10, 7), new Point(14, 10)),
        new Rectangle(new Point(18, 8), new Point(23, 10)),
        new Rectangle(new Point(10, 17), new Point(14, 19)),
        new Rectangle(new Point(18, 17), new Point(23, 21)),
    };

    /// <summary>
    /// The openings of the walls and the drawbridge, where nobody should stand.
    /// </summary>
    public static readonly IReadOnlyList<Rectangle> Passages = new List<Rectangle>
    {
        new Rectangle(new Point(3, 33), new Point(6, 35)),
        new Rectangle(new Point(120, 33), new Point(123, 35)),
        new Rectangle(new Point(90, 3), new Point(93, 5)),
        new Rectangle(new Point(61, 58), new Point(66, 60)),
        //Around the two posts, which are on both sides of the way to the drawbridge.
        new Rectangle(new Point(61, 19), new Point(66, 20)),
        new Rectangle(new Point(62, 21), new Point(65, 21)),
        new Rectangle(new Point(61, 22), new Point(66, 23)),
    };

    public static readonly IReadOnlyList<Rectangle> PatrolPlaces = new List<Point>
    {
        _residentialStreet,
        _plaza,
        _park,
        _southStreet,
        new Point(9, 34),   //West gate
        new Point(117, 34), //East gate
        new Point(91, 7),   //North gate
        new Point(63, 56),  //South gate
        new Point(63, 17),  //Castle courtyard
    }.Select(x => new Rectangle(x, PatrolPlaceRadius, PatrolPlaceRadius)).ToList();

    /// <summary>
    /// Where the map board writes the number of each place.
    /// </summary>
    public static readonly IReadOnlyDictionary<CityPlace, IReadOnlyList<Point>> BoardPlaces = new Dictionary<CityPlace, IReadOnlyList<Point>>
    {
        { CityPlace.Armory, new[] { new Point(47, 40) } },
        { CityPlace.Apothecary, new[] { new Point(47, 28) } },
        { CityPlace.Emporium, new[] { new Point(79, 28) } },
        { CityPlace.Pantry, new[] { new Point(79, 40) } },
        { CityPlace.Jewellery, new[] { new Point(103, 28) } },
        { CityPlace.Inn, new[] { new Point(105, 40) } },
        { CityPlace.Bank, new[] { new Point(79, 53) } },
        { CityPlace.Castle, new[] { new Point(63, 12) } },
        { CityPlace.TownCrier, new[] { new Point(63, 39) } },
        { CityPlace.Park, new[] { new Point(106, 13) } },
        { CityPlace.PremisesForRent, new[] { new Point(15, 40), new Point(47, 53), new Point(103, 53) } },
        { CityPlace.GeneralStore, new[] { new Point(15, 28) } },
    };

    private static readonly IReadOnlyList<Rectangle> _strollPlaces = new List<Point>
    {
        _residentialStreet,
        _plaza,
        _park,
        _southStreet,
    }.Select(x => new Rectangle(x, StrollPlaceRadius, StrollPlaceRadius)).ToList();

    /// <summary>
    /// Whether the city's people are hostile to the character's factions. They don't serve who is wanted.
    /// </summary>
    public static bool IsWanted(Character character, World world)
    {
        return character.Factions.Any(x => world.IsFactionHostileTo(CharacterFaction.Citizen, x));
    }

    /// <summary>
    /// Its house and the places everyone strolls to. None for who has no home.
    /// </summary>
    public static IReadOnlyList<Rectangle> GetStrollPlaces(Point home)
    {
        List<Rectangle> places = Houses.Where(x => x.Contains(home)).ToList();
        if (places.Any())
            places.AddRange(_strollPlaces);

        return places;
    }
}
