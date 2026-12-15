using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Characters.AI;

/// <summary>
/// Walks to one of several places, pauses there and goes to another one. It never pauses in a door, in a passage or next to
/// a door, and never steps on a transition.
/// </summary>
public class StrollBehavior : AIBehavior
{
    private readonly Random _random;
    private readonly Func<Character, IReadOnlyList<Rectangle>> _getPlaces;
    private readonly IReadOnlyList<Rectangle> _passages;
    private readonly int _minPause;
    private readonly int _maxPause;
    private List<Point> _path = new List<Point>();
    private Point _destination = Point.None;
    private int _remainingPause;

    /// <param name="getPlaces">Where that character goes. Without any, it doesn't stroll.</param>
    /// <param name="passages">Where nobody should stand, like gates.</param>
    /// <param name="minPause">In turns, as <paramref name="maxPause"/>.</param>
    public StrollBehavior(Random random, Func<Character, IReadOnlyList<Rectangle>> getPlaces, IReadOnlyList<Rectangle> passages, int minPause, int maxPause)
    {
        _random = random ?? throw new ArgumentNullException(nameof(random));
        _getPlaces = getPlaces ?? throw new ArgumentNullException(nameof(getPlaces));
        _passages = passages ?? throw new ArgumentNullException(nameof(passages));
        _minPause = minPause;
        _maxPause = maxPause;
        //So the ones that start together don't all leave at once.
        _remainingPause = _random.Next(maxPause + 1);
    }

    public CharacterAction GetAction(Character performer, World world)
    {
        IReadOnlyList<Rectangle> places = _getPlaces(performer);
        if (!places.Any())
            return null;

        TileMap map = world.CurrentMap;
        Point position = map.GetInhabitantPosition(performer);
        if (_remainingPause > 0 && CanStandAt(position, map))
        {
            _remainingPause--;
            return new PassAction();
        }

        _remainingPause = 0;
        if (!CanFollowPath(position, map))
            _path = ChoosePath(performer, position, places, map);

        if (!_path.Any())
            return MakeRoom(position, map);

        Point nextPosition = _path.First();
        _path.RemoveAt(0);
        if (!_path.Any())
        {
            _destination = Point.None;
            _remainingPause = _random.Next(_minPause, _maxPause + 1);
        }

        return new WalkAction(nextPosition - position);
    }

    public void OnPlayerLeftMap()
    {

    }

    //Something may be in the way, or another behavior may have moved the character away from it.
    private bool CanFollowPath(Point position, TileMap map)
    {
        return _path.Any() && _path.First().IsAdjacent(position) && !map.IsOccupied(_path.First());
    }

    private List<Point> ChoosePath(Character performer, Point position, IReadOnlyList<Rectangle> places, TileMap map)
    {
        WalkingDistances distances = new WalkingDistances(map, new[] { position }, int.MaxValue, performer, true);

        //It keeps going to the same place around what got in its way.
        if (_destination != Point.None && distances.Get(_destination) > 0)
            return distances.GetPathTo(_destination);

        _destination = Point.None;
        foreach (Rectangle place in places.Where(x => !x.Contains(position)).OrderBy(_ => _random.Next()).ToList())
        {
            List<Point> destinations = place.Positions().Where(x => distances.Get(x) > 0 && CanPauseAt(x, map)).ToList();
            if (!destinations.Any())
                continue;

            _destination = destinations[_random.Next(destinations.Count)];
            return distances.GetPathTo(_destination);
        }

        return new List<Point>();
    }

    //With nowhere to go now, as when someone is in the only door, it moves around so it isn't in the way of who is blocking it.
    //Otherwise both could wait for each other forever, like a guard that comes in and a citizen that goes out.
    private CharacterAction MakeRoom(Point position, TileMap map)
    {
        List<Point> freeDirections = PointExtensions.OrthogonalDirections.Where(x => map.IsWalkable(position + x) && !map.IsOccupied(position + x)).ToList();
        List<Point> directions = freeDirections.Where(x => CanPauseAt(position + x, map)).ToList();
        if (!directions.Any() && !CanStandAt(position, map))
            directions = freeDirections.Where(x => CanStandAt(position + x, map)).ToList();

        return directions.Any() ? new WalkAction(directions[_random.Next(directions.Count)]) : new PassAction();
    }

    private bool CanStandAt(Point position, TileMap map)
    {
        return map.GetTransitionAt(position) is null
               && map.GetTile(position) is not (Tile.Door or Tile.WoodenDoor)
               && !_passages.Any(x => x.Contains(position));
    }

    private bool CanPauseAt(Point position, TileMap map)
    {
        return CanStandAt(position, map) && !IsNextToADoor(position, map);
    }

    public static bool IsNextToADoor(Point position, TileMap map)
    {
        return PointExtensions.OrthogonalDirections.Select(x => position + x).Any(x => !map.IsOutOfBounds(x) && map.GetTile(x) is Tile.Door or Tile.WoodenDoor);
    }
}
