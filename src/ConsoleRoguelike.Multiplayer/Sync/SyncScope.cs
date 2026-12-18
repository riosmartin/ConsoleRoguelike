using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Multiplayer.Sync;

/// <summary>
/// The part of the world an update can change, which the server compares and both sides hash: the current map (and the previous
/// one when the party just left it), the players, the entities the update's events refer to, and every entity they all reference.
/// Only the current map is simulated, so nothing else changes.
/// </summary>
public static class SyncScope
{
    public static StateCapture Capture(World world, TileMap previousMap, IEnumerable<Entity> eventEntities, IEnumerable<TileMap> affectedMaps = null)
    {
        StateCapture capture = new StateCapture();
        capture.AddMap(world.CurrentMap);
        if (previousMap is not null && previousMap != world.CurrentMap)
            capture.AddMap(previousMap);

        foreach (TileMap map in affectedMaps ?? Enumerable.Empty<TileMap>())
            capture.AddMap(map);

        foreach (Entity entity in world.Players.Cast<Entity>().Concat(eventEntities ?? Enumerable.Empty<Entity>()))
        {
            capture.AddEntity(entity);
        }

        return capture;
    }
}
