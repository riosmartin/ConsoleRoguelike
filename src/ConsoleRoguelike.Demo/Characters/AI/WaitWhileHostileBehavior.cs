using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters.AI;

/// <summary>
/// Stays where it is while it is hostile to anyone on its map, so it doesn't go back to where it was attacked.
/// </summary>
public class WaitWhileHostileBehavior : AIBehavior
{
    public CharacterAction GetAction(Character performer, World world)
    {
        bool isHostile = world.CurrentMap.Inhabitants.Values.Select(x => x.Object)
                                                            .OfType<Character>()
                                                            .Any(x => x.Id != performer.Id && performer.IsHostileTo(x, world));

        return isHostile ? new PassAction() : null;
    }

    public void OnPlayerLeftMap()
    {

    }
}
