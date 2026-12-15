using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Maps;
using System.Runtime.CompilerServices;

namespace ConsoleRoguelike.Demo.Characters.AI;

/// <summary>
/// The distances to the hunted players. All the hunters of a map share them, and they are only calculated again when one of
/// the players or of the obstacles moves. They can always be calculated again, so they aren't part of any state.
/// </summary>
public class HuntingDistances
{
    private static readonly ConditionalWeakTable<TileMap, HuntingDistances> _distancesByMap = new ConditionalWeakTable<TileMap, HuntingDistances>();

    private HashSet<Point> _targets = new HashSet<Point>();
    private HashSet<Point> _obstacles = new HashSet<Point>();
    private WalkingDistances _distances;

    public static WalkingDistances Get(TileMap map, HashSet<Point> targets)
    {
        return _distancesByMap.GetOrCreateValue(map).GetUpdated(map, targets);
    }

    private WalkingDistances GetUpdated(TileMap map, HashSet<Point> targets)
    {
        HashSet<Point> obstacles = map.Inhabitants.Values.Where(x => x.Object is not Character).Select(x => x.Position).ToHashSet();
        if (_distances is not null && _targets.SetEquals(targets) && _obstacles.SetEquals(obstacles))
            return _distances;

        _targets = new HashSet<Point>(targets);
        _obstacles = obstacles;
        _distances = WalkingDistances.IgnoringCharacters(map, targets);
        return _distances;
    }
}
