using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Maps.MapObjects;
using ConsoleRoguelike.GameRules.Shared;
using System.Collections.Concurrent;

namespace ConsoleRoguelike.GameRules.States;

/// <summary>
/// Captures maps and entities, following every reference: the maps connected by transitions and borders, what is on them,
/// and every entity that a captured one references. Each map and entity is captured once, in the order they are found.
/// It also resolves references to the live objects it captured.
/// </summary>
public class StateCapture : StateResolver
{
    //How many values each type wrote the last time, as entities of a type write the same ones.
    private static readonly ConcurrentDictionary<Type, int> _valueCounts = new ConcurrentDictionary<Type, int>();
    private readonly List<MapState> _maps = new List<MapState>();
    private readonly Dictionary<Guid, TileMap> _mapObjects = new Dictionary<Guid, TileMap>();
    private readonly Dictionary<Guid, Entity> _entityObjects = new Dictionary<Guid, Entity>();
    private readonly HashSet<Guid> _knownMaps = new HashSet<Guid>();
    private readonly List<EntityState> _entities = new List<EntityState>();
    private readonly HashSet<Guid> _knownEntities = new HashSet<Guid>();
    private readonly Queue<Entity> _pendingEntities = new Queue<Entity>();

    public IReadOnlyList<MapState> Maps => _maps;
    public IReadOnlyList<EntityState> Entities => _entities;

    /// <summary>
    /// The live entities captured, by id.
    /// </summary>
    public IReadOnlyDictionary<Guid, Entity> EntityObjects => _entityObjects;

    /// <summary>
    /// The live maps captured, by id.
    /// </summary>
    public IReadOnlyDictionary<Guid, TileMap> MapObjects => _mapObjects;

    /// <summary>
    /// Captures the map and what is on it, without following its transitions and borders.
    /// </summary>
    public void AddMap(TileMap map)
    {
        if (_knownMaps.Add(map.Id))
        {
            _mapObjects.Add(map.Id, map);
            _maps.Add(CaptureMap(map));
        }

        CapturePendingEntities();
    }

    /// <summary>
    /// Captures the map, every map connected to it, and what is on them.
    /// </summary>
    public void AddMaps(TileMap firstMap)
    {
        Queue<TileMap> pendingMaps = new Queue<TileMap>();
        if (_knownMaps.Add(firstMap.Id))
            pendingMaps.Enqueue(firstMap);

        while (pendingMaps.Any())
        {
            TileMap map = pendingMaps.Dequeue();
            _mapObjects.Add(map.Id, map);
            _maps.Add(CaptureMap(map));

            //Borders in a fixed order, so a restored world (whose borders are added in that order) is visited in the same order.
            IEnumerable<TileMap> neighbors = map.Transitions.Values.Select(x => x.DestinationMap).Concat(map.BorderingMaps.OrderBy(x => x.Key).Select(x => x.Value));
            foreach (TileMap neighbor in neighbors.Where(x => _knownMaps.Add(x.Id)))
            {
                pendingMaps.Enqueue(neighbor);
            }
        }

        CapturePendingEntities();
    }

    /// <summary>
    /// Captures the entity and everything it references, if it wasn't captured yet.
    /// </summary>
    public void AddEntity(Entity entity)
    {
        Enqueue(entity);
        CapturePendingEntities();
    }

    public Entity ResolveEntity(Guid id)
    {
        return _entityObjects.TryGetValue(id, out Entity entity) ? entity : throw new KeyNotFoundException($"No captured entity has the id {id}");
    }

    public TileMap ResolveMap(Guid id)
    {
        return _mapObjects.TryGetValue(id, out TileMap map) ? map : throw new KeyNotFoundException($"No captured map has the id {id}");
    }

    private void Enqueue(Entity entity)
    {
        if (_knownEntities.Add(entity.Id))
        {
            _entityObjects.Add(entity.Id, entity);
            _pendingEntities.Enqueue(entity);
        }
    }

    private void CapturePendingEntities()
    {
        while (_pendingEntities.Any())
        {
            Entity entity = _pendingEntities.Dequeue();
            if (entity is not Restorable restorable)
                throw new NotSupportedException($"{entity.GetType().Name} can't be captured because it isn't {nameof(Restorable)}");

            Type type = entity.GetType();
            StateWriter writer = new StateWriter(Enqueue, _valueCounts.GetValueOrDefault(type));
            restorable.CaptureState(writer);
            Dictionary<string, object> values = writer.TakeValues();
            _valueCounts[type] = values.Count;
            _entities.Add(new EntityState(StateTypes.GetName(type), entity.Id, values));
        }
    }

    private MapState CaptureMap(TileMap map)
    {
        byte[] tiles = new byte[map.Width * map.Height];
        byte[] visibility = new byte[map.Width * map.Height];
        for (int x = 0; x < map.Width; x++)
        {
            for (int y = 0; y < map.Height; y++)
            {
                tiles[y * map.Width + x] = (byte)map.Tiles[x, y];
                visibility[y * map.Width + x] = (byte)map.GetVisibility(new Point(x, y));
            }
        }

        List<InhabitantPlacementState> inhabitants = new List<InhabitantPlacementState>();
        foreach (MapObject<TileInhabitant> inhabitant in map.Inhabitants.Values)
        {
            Enqueue(inhabitant.Object);
            inhabitants.Add(new InhabitantPlacementState(inhabitant.Object.Id, inhabitant.Position));
        }

        List<ItemPileState> itemPiles = new List<ItemPileState>();
        foreach (KeyValuePair<Point, ItemContainer> itemPile in map.ItemContainers)
        {
            itemPile.Value.Items.ForEach(Enqueue);
            itemPiles.Add(new ItemPileState(itemPile.Key, itemPile.Value.Items.Select(x => x.Id).ToList()));
        }

        return new MapState(map.Id,
                            map.Width,
                            map.Height,
                            tiles,
                            visibility,
                            map.VisibleTiles.ToList(),
                            inhabitants,
                            itemPiles,
                            map.Transitions.Select(x => new TransitionState(x.Key, x.Value.DestinationMap.Id, x.Value.DestinationPosition)).ToList(),
                            map.BorderingMaps.OrderBy(x => x.Key).ToDictionary(x => x.Key, x => x.Value.Id))
        {
            NameId = map.NameId,
            PopulationRules = map.PopulationRules.ToList(),
            Premises = map.Premises.ToList(),
            HasDaylight = map.HasDaylight,
            IsWilderness = map.IsWilderness,
            DepletedResources = map.DepletedResources.ToList(),
            LitInterior = map.LitInterior.ToList(),
        };
    }
}
