using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Skills.Abilities;

public static class MobilityAbilityRules
{
    public static bool CanLand(World world, Point point) => !world.CurrentMap.IsOutOfBounds(point) &&
        world.CurrentMap.IsWalkable(point) && !world.CurrentMap.IsOccupied(point) &&
        world.CurrentMap.GetTransitionAt(point) is null && !world.CurrentMap.IsNextToExit(point) &&
        world.CurrentMap.GetTile(point) is not (Tile.VoidFloor or Tile.Door or Tile.WoodenDoor) &&
        !world.CurrentMap.Premises.Any(x => x.Contains(point) && !world.IsOpen(x));

    public static void Move(Character caster, Point destination, World world, EventBag events)
    {
        Point previous = world.CurrentMap.GetInhabitantPosition(caster);
        world.CurrentMap.MoveInhabitant(caster, destination);
        events.AddEvent(new CharacterTeleportedEvent(caster, previous, destination));
    }
}