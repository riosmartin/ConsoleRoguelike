using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Characters.AI;

/// <summary>
/// Goes after the players it is hostile to, knowing where they are in its map without seeing them. It keeps nothing, so it
/// works the same after loading a game, and it never steps on a transition.
/// </summary>
public class HuntBehavior : AIBehavior
{
    //How far it looks for a way around whoever is in its way. It is more than half the counter of any shop.
    private const int DetourDistance = 12;

    public CharacterAction GetAction(Character performer, World world)
    {
        HashSet<Point> targets = world.GetLivingPlayers().Where(x => performer.IsHostileTo(x, world) && world.IsAwareOf(performer, x))
                                                         .Select(x => world.CurrentMap.GetInhabitantPosition(x))
                                                         .ToHashSet();
        if (!targets.Any()) { performer.PursuitTargetId = null; return null; }
        performer.PursuitTargetId = world.GetLivingPlayers().Where(x => targets.Contains(world.CurrentMap.GetInhabitantPosition(x)))
            .OrderBy(x => world.CurrentMap.GetInhabitantPosition(x).Distance(world.CurrentMap.GetInhabitantPosition(performer))).First().Id;

        Point position = world.CurrentMap.GetInhabitantPosition(performer);
        List<Point> adjacentTargets = targets.Where(x => position.IsAdjacent(x)).ToList();
        if (adjacentTargets.Any())
            return new MeleeAttackAction(adjacentTargets.First());

        WalkingDistances distancesToTargets = HuntingDistances.Get(world.CurrentMap, targets);
        WalkingDistances surroundings = new WalkingDistances(world.CurrentMap, new[] { position }, DetourDistance, performer, true);
        List<Point> closerPositions = surroundings.Positions.Where(x => distancesToTargets.Get(x) is not null).ToList();

        //They are somewhere that can't be reached from here.
        if (!closerPositions.Any())
            return null;

        //The tile nearest to them among the ones it can reach around who is in the way, so it doesn't go back and forth.
        Point destination = closerPositions.OrderBy(x => distancesToTargets.Get(x)).ThenBy(x => surroundings.Get(x)).First();
        if (destination == position)
            return new PassAction();

        return new WalkAction(surroundings.GetPathTo(destination).First() - position);
    }

    public void OnPlayerLeftMap()
    {

    }
}
