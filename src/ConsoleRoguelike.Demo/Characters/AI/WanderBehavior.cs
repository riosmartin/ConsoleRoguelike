using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters.AI;

/// <summary>
/// Stays still most of the time, and sometimes takes a step in a random direction.
/// </summary>
public class WanderBehavior : AIBehavior
{
    private readonly Random _random;
    private readonly int _stepChance;

    /// <param name="stepChance">From 0 to 100.</param>
    public WanderBehavior(Random random, int stepChance)
    {
        _random = random ?? throw new ArgumentNullException(nameof(random));
        _stepChance = stepChance;
    }

    public CharacterAction GetAction(Character performer, World world)
    {
        if (_random.Next(100) >= _stepChance)
            return null;

        Point performerPosition = world.CurrentMap.GetInhabitantPosition(performer);
        List<Point> directions = PointExtensions.OrthogonalDirections.Where(x => CanStepOn(performerPosition + x, world)).ToList();

        return directions.Any() ? new WalkAction(directions[_random.Next(directions.Count)]) : null;
    }

    public void OnPlayerLeftMap()
    {

    }

    private static bool CanStepOn(Point position, World world)
    {
        return world.CurrentMap.IsWalkable(position) && !world.CurrentMap.IsOccupied(position) && world.CurrentMap.GetTransitionAt(position) is null;
    }
}
