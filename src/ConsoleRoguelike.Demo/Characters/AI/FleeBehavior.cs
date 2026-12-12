using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters.AI;

/// <summary>
/// Runs away from the detected characters, to the tile that takes them the longest to reach.
/// </summary>
public class FleeBehavior : AIBehavior
{
    private const int MaxFleeDistance = 8;
    private const int MaxThreatDistance = 20;

    private readonly CharacterDetector _threatDetector;

    public FleeBehavior(CharacterDetector threatDetector)
    {
        _threatDetector = threatDetector ?? throw new ArgumentNullException(nameof(threatDetector));
    }

    public CharacterAction GetAction(Character performer, World world)
    {
        List<Character> threats = _threatDetector.Detect(performer, world);
        if (!threats.Any())
            return null;

        Point performerPosition = world.CurrentMap.GetInhabitantPosition(performer);
        WalkingDistances reachableTiles = new WalkingDistances(world.CurrentMap, new[] { performerPosition }, MaxFleeDistance, performer);
        WalkingDistances threatDistances = new WalkingDistances(world.CurrentMap, threats.Select(world.CurrentMap.GetInhabitantPosition), MaxThreatDistance, performer);

        Point destination = reachableTiles.Positions.OrderByDescending(x => threatDistances.Get(x) ?? int.MaxValue)
                                                    .ThenBy(x => reachableTiles.Get(x))
                                                    .First();

        //It is cornered, or already in the safest place.
        if (destination == performerPosition)
            return new PassAction();

        return new WalkAction(reachableTiles.GetPathTo(destination).First() - performerPosition);
    }

    public void OnPlayerLeftMap()
    {

    }
}
