using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Multiplayer.Messages;
using ConsoleRoguelike.Multiplayer.Serialization;

namespace ConsoleRoguelike.Multiplayer.Sync;

/// <summary>
/// A client's copy of the world: restored from a full snapshot, and changed only by the server's updates. It keeps the last
/// captured values of every entity, so a change to a few values restores the entity from all of them.
/// </summary>
public class WorldReplica
{
    private readonly StateRestore _restore;
    private readonly Dictionary<Guid, Dictionary<string, object>> _values;
    private readonly StateJsonSerializer _serializer;
    private WorldProgressState _progress;

    public World World { get; }

    /// <summary>
    /// Resolves references to the replica's maps and entities, including the ones no longer in the world.
    /// </summary>
    public StateResolver Resolver => _restore;

    public WorldReplica(WorldState state, WorldProperties properties, StateJsonSerializer serializer)
    {
        _serializer = serializer ?? throw new ArgumentNullException(nameof(serializer));
        _restore = new StateRestore(state.Maps, state.Entities);
        _values = state.Entities.ToDictionary(x => x.Id, x => new Dictionary<string, object>(x.Values));
        World = World.RestoreState(_restore, state, properties);
        _progress = World.CaptureProgress();
    }

    /// <summary>
    /// Applies an update and returns its events, made of the replica's own objects, and whether the replica now hashes as the
    /// server's world did. An update that isn't verified counts as matching: one without a hash, and one a newer update follows,
    /// unless it changes the map, as those are always verified.
    /// </summary>
    public (List<Event> Events, bool Matches) Apply(StateUpdate update, NetworkIds ids, bool verify = true)
    {
        TileMap previousMap = World.CurrentMap;

        _restore.AddEntities(update.Created);
        update.Created.ForEach(x => _values[x.Id] = new Dictionary<string, object>(x.Values));

        foreach (EntityChange change in update.Changed)
        {
            Guid id = ids.GetGuid(change.Entity);
            CapturedValues.Apply(_values[id], change.Values);
            _restore.RestoreEntity(id, _values[id]);
        }

        update.Maps.ForEach(x => ApplyMap(x, ids));
        ApplyProgress(update.Progress, ids);
        World.UpdateVisibility();

        List<Event> events = update.Events.Select(x => (Event)StateValues.Restore(x, typeof(Event), _restore)).ToList();
        if (update.Hash is null || (!verify && World.CurrentMap == previousMap && update.AffectedMaps.Count == 0))
            return (events, true);

        HashSet<Entity> eventEntities = new HashSet<Entity>();
        events.ForEach(x => StateValues.Capture(x, entity => eventEntities.Add(entity)));
        StateCapture scope = SyncScope.Capture(World, previousMap, eventEntities, update.AffectedMaps.Select(x => _restore.GetMap(ids.GetGuid(x))));

        return (events, StateHash.Compute(scope, _progress, _serializer) == update.Hash);
    }

    private void ApplyMap(MapChange change, NetworkIds ids)
    {
        TileMap map = _restore.GetMap(ids.GetGuid(change.Map));

        //Removals first, then moves, then additions, so nobody is added on a tile that is being left in the same update.
        foreach (int removed in change.Removed)
        {
            map.RemoveInhabitant((TileInhabitant)_restore.ResolveEntity(ids.GetGuid(removed)));
        }
        foreach (PlacementChange placement in change.Placed)
        {
            TileInhabitant inhabitant = (TileInhabitant)_restore.ResolveEntity(ids.GetGuid(placement.Entity));
            if (map.InhabitantExists(inhabitant))
                map.MoveInhabitant(inhabitant, placement.Position);
        }
        foreach (PlacementChange placement in change.Placed)
        {
            TileInhabitant inhabitant = (TileInhabitant)_restore.ResolveEntity(ids.GetGuid(placement.Entity));
            if (!map.InhabitantExists(inhabitant))
                map.AddInhabitant(inhabitant, placement.Position);
        }

        foreach (Point position in change.RemovedPiles)
        {
            map.ItemContainers.Remove(position);
        }
        foreach (ItemPileChange pile in change.Piles)
        {
            List<Item> items = pile.Items.Select(x => (Item)_restore.ResolveEntity(ids.GetGuid(x))).ToList();
            if (map.ItemContainers.TryGetValue(pile.Position, out ItemContainer container))
            {
                container.Items.Clear();
                container.Items.AddRange(items);
            }
            else
            {
                map.ItemContainers.Add(pile.Position, new ItemContainer(items));
            }
        }

        if (change.DepletedResources is not null) map.DepletedResources = change.DepletedResources.ToList();
        if (change.Tiles is not null)
        {
            for (int i = 0; i < change.Tiles.Length; i++)
            {
                map.SetTile(i % map.Width, i / map.Width, (Tile)change.Tiles[i]);
            }
        }

        if (change.Explored is not null)
        {
            map.Explore(change.Explored);
            map.SetVisibleTiles(change.Visible.ToHashSet());
        }
    }

    private void ApplyProgress(ProgressChange change, NetworkIds ids)
    {
        _progress = new WorldProgressState(ids.GetGuid(change.CurrentMap),
                                           change.Round,
                                           change.TimeMode,
                                           new TurnQueueState(change.TurnQueue?.Select(ids.GetGuid).ToList() ?? _progress.TurnQueue.Characters, change.TurnIndex, change.CurrentRemoved),
                                           change.HostileFactions ?? _progress.HostileFactions)
        {
            Speed = change.Speed,
        };
        World.RestoreProgress(_progress, _restore);
    }
}
