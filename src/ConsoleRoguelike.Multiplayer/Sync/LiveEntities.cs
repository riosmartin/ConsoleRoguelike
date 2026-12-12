using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.Multiplayer.Sync;

/// <summary>
/// The server's live maps and entities by id, gathered from its captures, so the actions players send can be resolved
/// (also entities no longer in the world).
/// </summary>
public class LiveEntities : StateResolver
{
    private readonly Dictionary<Guid, Entity> _entities = new Dictionary<Guid, Entity>();
    private readonly Dictionary<Guid, TileMap> _maps = new Dictionary<Guid, TileMap>();

    public void Add(StateCapture capture)
    {
        foreach (KeyValuePair<Guid, Entity> entity in capture.EntityObjects)
        {
            _entities[entity.Key] = entity.Value;
        }
        foreach (KeyValuePair<Guid, TileMap> map in capture.MapObjects)
        {
            _maps[map.Key] = map.Value;
        }
    }

    public Entity ResolveEntity(Guid id)
    {
        return _entities.TryGetValue(id, out Entity entity) ? entity : throw new KeyNotFoundException($"The server knows no entity {id}");
    }

    public TileMap ResolveMap(Guid id)
    {
        return _maps.TryGetValue(id, out TileMap map) ? map : throw new KeyNotFoundException($"The server knows no map {id}");
    }
}
