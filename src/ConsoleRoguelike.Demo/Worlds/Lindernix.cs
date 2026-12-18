using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Factions;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Worlds;

/// <summary>
/// The places of Lindernix that its people use. They go with the tiles of its level.
/// </summary>
public static class Lindernix
{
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
