using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Characters.AI;

/// <summary>
/// Walks to a random place nearby, then to another one, and so on.
/// </summary>
public class RoamBehavior : AIBehavior
{
    private const int MinDistance = 8;
    private const int MaxDistance = 15;

    private readonly Random _random;
    private readonly bool _avoidsTransitions;
    private List<Point> _path = new List<Point>();

    /// <param name="avoidsTransitions">It doesn't walk through transitions either.</param>
    public RoamBehavior(Random random, bool avoidsTransitions = false)
    {
        _random = random ?? throw new ArgumentNullException(nameof(random));
        _avoidsTransitions = avoidsTransitions;
    }

    public CharacterAction GetAction(Character performer, World world)
    {
        Point performerPosition = world.CurrentMap.GetInhabitantPosition(performer);

        if (!CanFollowPath(performerPosition, world.CurrentMap))
            _path = ChoosePath(performer, performerPosition, world.CurrentMap);

        if (!_path.Any())
            return null;

        Point nextPosition = _path.First();
        _path.RemoveAt(0);
        return new WalkAction(nextPosition - performerPosition);
    }

    public void OnPlayerLeftMap()
    {

    }

    //Something may be blocking the way, or another behavior may have moved the character away from it.
    private bool CanFollowPath(Point performerPosition, TileMap map)
    {
        return _path.Any() && _path.First().IsAdjacent(performerPosition) && !map.IsOccupied(_path.First());
    }

    private List<Point> ChoosePath(Character performer, Point performerPosition, TileMap map)
    {
        WalkingDistances distances = new WalkingDistances(map, new[] { performerPosition }, MaxDistance, performer, _avoidsTransitions);
        List<Point> destinations = distances.Positions.Where(x => x != performerPosition && CanStopAt(x, map)).ToList();
        List<Point> farDestinations = destinations.Where(x => distances.Get(x) >= MinDistance).ToList();

        //In a small closed area there is nowhere far to go.
        if (farDestinations.Any())
            destinations = farDestinations;

        return destinations.Any() ? distances.GetPathTo(destinations[_random.Next(destinations.Count)]) : new List<Point>();
    }

    //It would be in the way of the player.
    private static bool CanStopAt(Point position, TileMap map)
    {
        return map.GetTransitionAt(position) is null && map.GetTile(position) is not (Tile.Door or Tile.WoodenDoor);
    }
}
