using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Shared;
using System.Reflection;

namespace ConsoleRoguelike.GameRules.States;

/// <summary>
/// Restores captured maps and entities:
/// <list type="number">
/// <item>Creates the maps with their tiles and visibility.</item>
/// <item>Creates every entity through its public constructor with a <see cref="Guid"/> id parameter (the one with most parameters).
/// The other arguments are the captured values of the same name; if there is none, the type's default, a new instance of types
/// with a parameterless constructor, or null. Entities that a constructor needs are created first.</item>
/// <item>Places the inhabitants, item piles, transitions and borders on the maps.</item>
/// <item>Restores the state of every entity, now that every reference can be resolved.</item>
/// </list>
/// </summary>
public class StateRestore : StateResolver
{
    private Characters.Skills.CharacterAbilities _characterAbilities;
    private readonly Dictionary<Guid, TileMap> _maps = new Dictionary<Guid, TileMap>();
    private readonly Dictionary<Guid, EntityState> _entityStates;
    private readonly Dictionary<Guid, Entity> _entities = new Dictionary<Guid, Entity>();
    private readonly HashSet<Guid> _entitiesBeingCreated = new HashSet<Guid>();

    public StateRestore(IEnumerable<MapState> maps, IEnumerable<EntityState> entities)
    {
        List<MapState> mapStates = maps.ToList();
        _entityStates = entities.ToDictionary(x => x.Id);

        foreach (MapState mapState in mapStates)
        {
            _maps.Add(mapState.Id, CreateMap(mapState));
        }

        foreach (Guid id in _entityStates.Keys)
        {
            ResolveEntity(id);
        }

        foreach (MapState mapState in mapStates)
        {
            Place(mapState);
        }

        foreach (EntityState entityState in _entityStates.Values)
        {
            ((Restorable)_entities[entityState.Id]).RestoreState(new StateReader(entityState.Id, entityState.Values, this));
        }
        UpgradeLegacyEquipment();
    }

    private void UpgradeLegacyEquipment()
    {
        var wearers = new Dictionary<Guid, Characters.Character>();
        foreach (var character in _entities.Values.OfType<Characters.Humanoid>())
            foreach (var part in Enum.GetValues<Characters.Bodies.BodyPart>())
                if (character.GetEquipment(part) is Characters.Equipments.BaseEquipment equipment)
                    wearers[equipment.Id] = character;
        var events = new Events.EventBag();
        foreach (var equipment in _entities.Values.OfType<Characters.Equipments.BaseEquipment>())
            equipment.FinishLegacyUpgrade(wearers.GetValueOrDefault(equipment.Id), events);
    }

    /// <summary>
    /// Creates more entities, which may refer to the ones already restored, and restores their state.
    /// </summary>
    public void AddEntities(IEnumerable<EntityState> entities)
    {
        List<EntityState> states = entities.ToList();
        foreach (EntityState state in states)
        {
            _entityStates[state.Id] = state;
        }

        foreach (EntityState state in states)
        {
            ResolveEntity(state.Id);
        }

        foreach (EntityState state in states)
        {
            RestoreEntity(state.Id, state.Values);
            if (_entities[state.Id] is Characters.BaseCharacter character)
                character.BindAbilities(_characterAbilities, new Events.EventBag());
        }
    }

    /// <summary>
    /// Sets the state of an entity already restored again, from new captured values.
    /// </summary>
    public void RestoreEntity(Guid id, IReadOnlyDictionary<string, object> values)
    {
        ((Restorable)ResolveEntity(id)).RestoreState(new StateReader(id, values, this));
    }

    public void BindAbilities(Characters.Skills.CharacterAbilities abilities)
    {
        _characterAbilities = abilities;
        foreach (var character in _entities.Values.OfType<Characters.BaseCharacter>())
            character.BindAbilities(abilities, new Events.EventBag());
    }

    public T GetEntity<T>(Guid id) where T : Entity
    {
        return (T)ResolveEntity(id);
    }

    public TileMap GetMap(Guid id)
    {
        return ResolveMap(id);
    }

    public Entity ResolveEntity(Guid id)
    {
        if (_entities.TryGetValue(id, out Entity entity))
            return entity;

        if (!_entityStates.TryGetValue(id, out EntityState state))
            throw new KeyNotFoundException($"The captured state has no entity {id}");

        if (!_entitiesBeingCreated.Add(id))
            throw new InvalidOperationException($"The entity {id} ({state.Type}) needs itself to be created");

        entity = Create(state);
        _entitiesBeingCreated.Remove(id);
        _entities.Add(id, entity);
        return entity;
    }

    public TileMap ResolveMap(Guid id)
    {
        return _maps.TryGetValue(id, out TileMap map) ? map : throw new KeyNotFoundException($"The captured state has no map {id}");
    }

    private Entity Create(EntityState state)
    {
        Type type = StateTypes.Resolve(state.Type);
        if (!typeof(Restorable).IsAssignableFrom(type))
            throw new NotSupportedException($"{type.Name} can't be restored because it isn't {nameof(Restorable)}");

        ConstructorInfo constructor = type.GetConstructors()
                                          .Where(x => x.GetParameters().Any(IsIdParameter))
                                          .OrderByDescending(x => x.GetParameters().Length)
                                          .FirstOrDefault()
                                      ?? throw new NotSupportedException($"{type.Name} can't be restored: it needs a public constructor with a Guid id parameter");

        StateReader reader = new StateReader(state.Id, state.Values, this);
        object[] arguments = constructor.GetParameters()
                                        .Select(x => IsIdParameter(x) ? state.Id : reader.Has(x.Name) ? reader.Read(x.Name, x.ParameterType) : GetDefaultArgument(x.ParameterType))
                                        .ToArray();
        return (Entity)constructor.Invoke(arguments);
    }

    private static bool IsIdParameter(ParameterInfo parameter)
    {
        return parameter.ParameterType == typeof(Guid) && string.Equals(parameter.Name, "id", StringComparison.OrdinalIgnoreCase);
    }

    private static object GetDefaultArgument(Type type)
    {
        if (type.IsValueType)
            return Activator.CreateInstance(type);

        return !type.IsAbstract && type.GetConstructor(Type.EmptyTypes) is not null ? Activator.CreateInstance(type) : null;
    }

    private static TileMap CreateMap(MapState state)
    {
        Tile[,] tiles = new Tile[state.Width, state.Height];
        TileVisibility[,] visibility = new TileVisibility[state.Width, state.Height];
        for (int x = 0; x < state.Width; x++)
        {
            for (int y = 0; y < state.Height; y++)
            {
                tiles[x, y] = (Tile)state.Tiles[y * state.Width + x];
                visibility[x, y] = (TileVisibility)state.Visibility[y * state.Width + x];
            }
        }

        TileMap map = new TileMap(state.Id, tiles)
        {
            NameId = state.NameId,
            PopulationRules = state.PopulationRules.ToList(),
            Premises = state.Premises.ToList(),
            HasDaylight = state.HasDaylight,
            IsWilderness = state.IsWilderness,
            DepletedResources = state.DepletedResources.ToList(),
            LitInterior = state.LitInterior.ToList(),
        };
        map.RestoreVisibility(visibility, state.VisibleTiles.ToHashSet());
        return map;
    }

    private void Place(MapState state)
    {
        TileMap map = _maps[state.Id];
        foreach (InhabitantPlacementState inhabitant in state.Inhabitants)
        {
            map.AddInhabitant((TileInhabitant)ResolveEntity(inhabitant.Id), inhabitant.Position);
        }

        foreach (ItemPileState itemPile in state.ItemPiles)
        {
            map.ItemContainers.Add(itemPile.Position, new ItemContainer(itemPile.Items.Select(x => (Item)ResolveEntity(x)).ToList()));
        }

        foreach (TransitionState transition in state.Transitions)
        {
            map.Transitions.Add(transition.Position, new MapTransition(ResolveMap(transition.DestinationMap), transition.DestinationPosition));
        }

        foreach (KeyValuePair<MapBorder, Guid> border in state.BorderingMaps)
        {
            map.BorderingMaps.Add(border.Key, ResolveMap(border.Value));
        }
    }
}
