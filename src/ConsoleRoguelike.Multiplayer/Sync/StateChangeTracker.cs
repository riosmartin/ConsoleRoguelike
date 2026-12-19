using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Multiplayer.Sync;

/// <summary>
/// The server's memory of what it last sent: the captured state of every entity and map, and the world's progress.
/// After each turn it captures the <see cref="SyncScope"/> again and reports what is different, field by field.
/// Every client receives the same changes, so one tracker serves them all.
/// </summary>
public class StateChangeTracker
{
    private readonly Dictionary<Guid, EntityState> _entities = new Dictionary<Guid, EntityState>();
    private readonly Dictionary<Guid, MapState> _maps = new Dictionary<Guid, MapState>();
    private WorldProgressState _progress;

    /// <summary>
    /// Starts from a full snapshot that every client received.
    /// </summary>
    public void Reset(WorldState state)
    {
        _entities.Clear();
        _maps.Clear();
        state.Entities.ForEach(x => _entities.Add(x.Id, x));
        state.Maps.ForEach(x => _maps.Add(x.Id, x));
        _progress = new WorldProgressState(state.CurrentMapId, state.CurrentRound, state.TimeMode, state.TurnQueue, state.HostileFactions) { Speed = state.Speed };
    }

    public TrackedChanges Capture(World world, TileMap previousMap, IEnumerable<Entity> eventEntities, IEnumerable<TileMap> affectedMaps = null)
    {
        StateCapture scope = SyncScope.Capture(world, previousMap, eventEntities, affectedMaps);

        List<EntityState> created = new List<EntityState>();
        List<TrackedEntityChange> changed = new List<TrackedEntityChange>();
        foreach (EntityState entity in scope.Entities)
        {
            if (!_entities.TryGetValue(entity.Id, out EntityState previous))
            {
                created.Add(entity);
            }
            else
            {
                Dictionary<string, object> difference = CapturedValues.Diff(previous.Values, entity.Values);
                if (difference.Any())
                    changed.Add(new TrackedEntityChange(entity.Id, difference));
            }
            _entities[entity.Id] = entity;
        }

        List<TrackedMapChange> maps = new List<TrackedMapChange>();
        foreach (MapState map in scope.Maps)
        {
            MapState previous = _maps[map.Id];
            TrackedMapChange change = Compare(previous, map);
            //Clients compute what is seen from where everybody ended. They can't know what was seen on the way by who left the map
            //or died in the same update.
            if (map.Id != world.CurrentMap.Id || world.Players.Any(x => change.Removed.Contains(x.Id))
                || affectedMaps?.Any() == true || WorldClock.IsDaylight(_progress.CurrentRound) != world.IsDaylight)
                change = WithVisibility(change, previous, map);
            if (!change.IsEmpty)
                maps.Add(change);
            _maps[map.Id] = map;
        }

        WorldProgressState progress = world.CaptureProgress();
        bool turnQueueChanged = !_progress.TurnQueue.Characters.SequenceEqual(progress.TurnQueue.Characters);
        bool hostileFactionsChanged = !_progress.HostileFactions.SequenceEqual(progress.HostileFactions);
        bool progressChanged = turnQueueChanged || hostileFactionsChanged || _progress.TimeMode != progress.TimeMode || _progress.Speed != progress.Speed || _progress.CurrentMapId != progress.CurrentMapId || _progress.CurrentRound != progress.CurrentRound
                               || _progress.TurnQueue.CurrentIndex != progress.TurnQueue.CurrentIndex || _progress.TurnQueue.CurrentCharacterRemoved != progress.TurnQueue.CurrentCharacterRemoved;
        _progress = progress;

        return new TrackedChanges(created, changed, maps, progress, turnQueueChanged, hostileFactionsChanged, progressChanged, scope);
    }

    private static TrackedMapChange Compare(MapState before, MapState after)
    {
        Dictionary<Guid, Point> previousPlacements = before.Inhabitants.ToDictionary(x => x.Id, x => x.Position);
        HashSet<Guid> currentInhabitants = after.Inhabitants.Select(x => x.Id).ToHashSet();
        Dictionary<Point, List<Guid>> previousPiles = before.ItemPiles.ToDictionary(x => x.Position, x => x.Items);
        HashSet<Point> currentPiles = after.ItemPiles.Select(x => x.Position).ToHashSet();

        return new TrackedMapChange(after.Id,
                                    after.Inhabitants.Where(x => !previousPlacements.TryGetValue(x.Id, out Point position) || position != x.Position).ToList(),
                                    before.Inhabitants.Select(x => x.Id).Where(x => !currentInhabitants.Contains(x)).ToList(),
                                    after.ItemPiles.Where(x => !previousPiles.TryGetValue(x.Position, out List<Guid> items) || !items.SequenceEqual(x.Items)).ToList(),
                                    before.ItemPiles.Select(x => x.Position).Where(x => !currentPiles.Contains(x)).ToList(),
                                    before.Tiles.SequenceEqual(after.Tiles) ? null : after.Tiles)
        {
            DepletedResources = before.DepletedResources.SequenceEqual(after.DepletedResources) ? null : after.DepletedResources
        };
    }

    private static TrackedMapChange WithVisibility(TrackedMapChange change, MapState before, MapState after)
    {
        List<Point> explored = new List<Point>();
        for (int i = 0; i < after.Visibility.Length; i++)
        {
            if (before.Visibility[i] == (byte)TileVisibility.Hidden && after.Visibility[i] != (byte)TileVisibility.Hidden)
                explored.Add(new Point(i % after.Width, i / after.Width));
        }

        if (!explored.Any() && before.VisibleTiles.ToHashSet().SetEquals(after.VisibleTiles))
            return change;

        return change with { Explored = explored, Visible = after.VisibleTiles };
    }
}
