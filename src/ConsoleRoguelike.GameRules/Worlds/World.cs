using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Factions;
using ConsoleRoguelike.GameRules.Engine;
using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.GameRules.Worlds;

public partial class World
{
    private readonly TurnQueue _turnQueue;
    private readonly Dictionary<CharacterFaction, HashSet<CharacterFaction>> _hostileFactions;
    private readonly List<PlayerCharacter> _players;
    private VisibilityInputs _visibilityInputs;
    private readonly Dictionary<(Point Position, int Range), HashSet<Point>> _playerFieldsOfView = new();
    //The last field of view a character's questions needed: an NPC asks several in its turn, and nothing moves meanwhile.
    private (VisibilityInputs Inputs, HashSet<Point> Tiles) _lastFieldOfView;
    public TileMap CurrentMap { get; private set; }

    /// <summary>
    /// Every player of the game, dead or alive. They play in the current map and travel together.
    /// </summary>
    public IReadOnlyList<PlayerCharacter> Players => _players;
    public WorldProperties Properties { get; private set; }
    public int CurrentRound { get; private set; }
    public string Clock => WorldClock.Format(CurrentRound);
    public int MinuteOfDay => WorldClock.MinuteOfDay(CurrentRound);
    public bool IsDaylight => WorldClock.IsDaylight(CurrentRound);
    public WorldLighting Lighting { get; } = new();

    /// <summary>
    /// How time passes: which <see cref="TimeSystem"/> plays this world.
    /// </summary>
    public TimeMode TimeMode { get; private set; } = TimeMode.TurnBased;

    /// <summary>
    /// How fast continuous time passes (<see cref="GameSpeed"/>).
    /// </summary>
    public int Speed { get; private set; } = GameSpeed.Fastest;

    /// <summary>
    /// The game is over when every player is dead.
    /// </summary>
    public bool AllPlayersDead => _players.All(x => x.IsDead);

    public World(List<PlayerCharacter> players, WorldProperties properties)
    {
        if (players is null)
            throw new ArgumentNullException(nameof(players));
        if (!players.Any())
            throw new ArgumentException("A world needs at least one player", nameof(players));

        _players = new List<PlayerCharacter>(players);
        _turnQueue = new TurnQueue(new List<Character>(), 0);
        _hostileFactions = new Dictionary<CharacterFaction, HashSet<CharacterFaction>>();
        Properties = properties;
        foreach (BaseCharacter player in _players)
            player.BindAbilities(properties?.CharacterAbilities, new EventBag());
    }

    public void SetMap(TileMap tileMap)
    {
        CurrentMap = tileMap;
    }

    /// <summary>
    /// Only sets the mode. Switching during a game is up to the <see cref="GameEngine"/>, which also prepares the turns.
    /// </summary>
    public void SetSpeed(int speed)
    {
        if (!GameSpeed.IsValid(speed))
            throw new ArgumentOutOfRangeException(nameof(speed), $"The speed must be between {GameSpeed.Fastest} and {GameSpeed.Slowest}");

        Speed = speed;
    }

    public void SetTimeMode(TimeMode timeMode)
    {
        TimeMode = timeMode;
    }

    public void Initialize()
    {
        foreach (BaseCharacter character in GetMaps().SelectMany(x => x.Inhabitants.Values).Select(x => x.Object).OfType<BaseCharacter>())
            character.BindAbilities(Properties?.CharacterAbilities, new EventBag());
        _turnQueue.SetCharacters(CurrentMap.Inhabitants.Values.Where(x => x.Object is Character).Select(x => x.Object as Character).ToList());
        UpdateVisibility();
    }

    /// <summary>
    /// Takes the party to another map: the traveler to the given position or the nearest free one, and every other living
    /// player to the free positions nearest to it from which one step can't leave the map. The characters of the previous map stay
    /// there without playing turns until the party comes back, and the hostility between them ends.
    /// </summary>
    /// <returns>The position where the traveler was placed.</returns>
    public Point ChangeMap(TileMap destinationMap, Point destinationPosition, PlayerCharacter traveler)
    {
        //The maps away don't change until now. There is no event, as the map is shown from scratch.
        TakeExpiredInhabitants(destinationMap);
        Point position = destinationMap.GetNearestFreePosition(destinationPosition);
        if (position == Point.None)
            throw new Exception($"Tried to change to a map without free tiles to place the player {traveler.Name}");

        List<PlayerCharacter> party = new List<PlayerCharacter> { traveler };
        party.AddRange(GetLivingPlayers().Where(x => x.Id != traveler.Id));

        foreach (Character character in CurrentMap.Inhabitants.Values.Select(x => x.Object).OfType<Character>())
        {
            character.OnPlayerLeftMap();
        }

        foreach (PlayerCharacter player in party)
        {
            CurrentMap.RemoveInhabitant(player);
        }

        destinationMap.AddInhabitant(traveler, position);
        foreach (PlayerCharacter player in party.Skip(1))
        {
            Point playerPosition = destinationMap.GetNearestFreePositionAwayFromExits(position);
            if (playerPosition == Point.None)
                throw new Exception($"Tried to change to a map without free tiles to place the player {player.Name}");

            destinationMap.AddInhabitant(player, playerPosition);
        }

        SetMap(destinationMap);

        //The traveler changes map during its turn, so it must still be the current character.
        List<Character> characters = new List<Character>(party);
        characters.AddRange(CurrentMap.Inhabitants.Values.Select(x => x.Object).OfType<Character>().Where(x => !party.Any(player => player.Id == x.Id)));
        _turnQueue.SetCharacters(characters);
        UpdateVisibility();

        return position;
    }

    /// <summary>
    /// The players that are alive, all of them in the current map, in the order of <see cref="Players"/>.
    /// </summary>
    public List<PlayerCharacter> GetLivingPlayers()
    {
        return _players.Where(x => !x.IsDead && CurrentMap.InhabitantExists(x)).ToList();
    }

    /// <summary>
    /// Updates which tiles of the current map the players see. The vision is shared: a tile is visible if any living player sees it.
    /// Once every player is dead, the last view is kept.
    /// </summary>
    public void UpdateVisibility()
    {
        List<PlayerCharacter> livingPlayers = GetLivingPlayers();
        if (!livingPlayers.Any())
            return;

        //It runs after every action, and most of them, as the NPCs' steps, don't change what the players see.
        Lighting.Refresh(CurrentMap, IsDaylight);
        VisibilityInputs inputs = VisibilityInputs.Of(CurrentMap, livingPlayers) with { LightingVersion = Lighting.Version };
        if (inputs.Matches(_visibilityInputs))
            return;

        HashSet<Point> visibleTiles = new HashSet<Point>();
        _playerFieldsOfView.Clear();
        foreach (PlayerCharacter player in livingPlayers)
        {
            Point position = CurrentMap.GetInhabitantPosition(player);
            HashSet<Point> fieldOfView = Lighting.VisibleTiles(CurrentMap, position, player.VisionRange);
            _playerFieldsOfView[(position, player.VisionRange)] = fieldOfView;
            visibleTiles.UnionWith(fieldOfView);
        }

        CurrentMap.SetVisibleTiles(visibleTiles);
        _visibilityInputs = inputs with { VisibilityVersion = CurrentMap.VisibilityVersion };
    }

    /// <summary>
    /// Records new discoveries during simulation, using each player's own view.
    /// </summary>
    public bool UpdatePlayerDiscoveries(EventBag eventBag)
    {
        UpdateVisibility();
        RefreshStealth();
        bool discovered = false;
        bool rangeChanged = false;
        foreach (PlayerCharacter player in GetLivingPlayers())
        {
            int range = player.VisionRange;
            HashSet<Point> visibleTiles = _playerFieldsOfView[(CurrentMap.GetInhabitantPosition(player), range)];
            foreach (Character character in GetVisibleCharacters(player, visibleTiles))
                discovered |= player.DiscoverCharacter(character, eventBag);
            rangeChanged |= player.VisionRange != range;
        }

        if (rangeChanged)
            UpdateVisibility();
        return discovered;
    }

    /// <summary>
    /// Whether the character sees a tile of the current map from where it is, with its own vision range.
    /// </summary>
    public bool CanSee(Character character, Point position)
    {
        return GetFieldOfView(character).Contains(position);
    }

    /// <summary>
    /// Whether the performer's target is still on the position. A player aims at who it saw there, or at nobody, so whoever took
    /// its place isn't a target. NPCs don't need to tell who they aim at, as they decide and act at once.
    /// </summary>
    public bool IsIntendedTarget(Character performer, Point position, TileInhabitant intendedTarget)
    {
        if (intendedTarget is null && performer is not PlayerCharacter)
            return true;

        return CurrentMap.GetInhabitantAt(position)?.Id == intendedTarget?.Id &&
            (intendedTarget is not Character target || IsVisibleToPartyOrObserver(performer, target));
    }

    /// <summary>
    /// The other characters of the current map that the character sees from where it is.
    /// </summary>
    public List<Character> GetVisibleCharacters(Character character)
    {
        return GetVisibleCharacters(character, GetFieldOfView(character));
    }

    private List<Character> GetVisibleCharacters(Character character, HashSet<Point> visibleTiles)
    {
        return CurrentMap.Inhabitants.Values.Where(x => visibleTiles.Contains(x.Position))
                                            .Select(x => x.Object)
                                            .OfType<Character>()
                                            .Where(x => x.Id != character.Id && IsAwareOf(character, x))
                                            .ToList();
    }

    //Never given out, as it may be given again.
    private HashSet<Point> GetFieldOfView(Character character)
    {
        Lighting.Refresh(CurrentMap, IsDaylight);
        VisibilityInputs inputs = VisibilityInputs.Of(CurrentMap, new[] { character }) with { LightingVersion = Lighting.Version };
        if (!inputs.Matches(_lastFieldOfView.Inputs))
            _lastFieldOfView = (inputs, Lighting.VisibleTiles(CurrentMap, CurrentMap.GetInhabitantPosition(character), character.VisionRange));

        return _lastFieldOfView.Tiles;
    }

    /// <summary>
    /// Makes a faction hostile to another one for the rest of the game, in every map.
    /// </summary>
    public void SetFactionHostility(CharacterFaction faction, CharacterFaction targetFaction, EventBag eventBag)
    {
        if (!_hostileFactions.ContainsKey(faction))
            _hostileFactions.Add(faction, new HashSet<CharacterFaction>());

        if (_hostileFactions[faction].Add(targetFaction))
            eventBag.AddEvent(new FactionBecameHostileEvent(faction, targetFaction));
    }

    public bool IsFactionHostileTo(CharacterFaction faction, CharacterFaction targetFaction)
    {
        return _hostileFactions.ContainsKey(faction) && _hostileFactions[faction].Contains(targetFaction);
    }

    public Character CurrentCharacter()
    {
        return _turnQueue.Current;
    }

    public void AdvanceTurn(EventBag eventBag = null)
    {
        if (_turnQueue.Advance())
            AdvanceRounds(1, eventBag ?? new EventBag());
    }

    public IEnumerable<TileMap> GetMaps()
    {
        HashSet<Guid> seen = new();
        Queue<TileMap> pending = new();
        pending.Enqueue(CurrentMap);
        while (pending.TryDequeue(out TileMap map))
        {
            if (!seen.Add(map.Id))
                continue;
            yield return map;
            foreach (TileMap next in map.Transitions.Values.Select(x => x.DestinationMap).Concat(map.BorderingMaps.Values))
                pending.Enqueue(next);
        }
    }

    public bool IsOpen(Premises premises) => premises.AlwaysOpen || IsDaylight;

    public bool IsServiceClosed(TileInhabitant inhabitant)
    {
        return CurrentMap.InhabitantExists(inhabitant) && CurrentMap.Premises.Any(x =>
            (x.Owner == inhabitant.Id || x.Contains(CurrentMap.GetInhabitantPosition(inhabitant))) && !IsOpen(x));
    }

    public void AdvanceRounds(int rounds, EventBag eventBag, bool sleeping = false)
    {
        int destination = checked(CurrentRound + rounds);
        while (CurrentRound < destination)
        {
            long boundary = WorldClock.NextBoundaryRound(CurrentRound, Properties?.ScheduleMinutes ?? WorldClock.DailyBoundaries);
            int expiry = NextBuffExpiryRound();
            CurrentRound = (int)Math.Min(Math.Min(destination, boundary), expiry);
            ExpireBuffs(eventBag);
            if (!sleeping) RefreshStealth();
            RemoveExpiredInhabitants(eventBag);
            if (CurrentRound != boundary)
                continue;
            Properties?.ScheduledUpdate?.Invoke(this, eventBag);
            if (!sleeping)
                UpdatePlayerDiscoveries(eventBag);
        }
    }

    public void Rest(PlayerCharacter requester, int hours, EventBag eventBag)
    {
        foreach (PlayerCharacter player in Players)
            player.SetNextAction(null);
        foreach (BaseCharacter character in _turnQueue.Characters.OfType<BaseCharacter>())
            character.ResetTurn();
        List<Character> order = new() { requester };
        order.AddRange(Players.Where(x => x != requester));
        order.AddRange(_turnQueue.Characters.Where(x => x is not PlayerCharacter));
        _turnQueue.SetCharacters(order);
        int restRounds = checked(hours * WorldClock.RoundsPerHour);
        foreach (BaseCharacter player in GetLivingPlayers().OfType<BaseCharacter>())
            player.RegenerateMana(restRounds, eventBag);
        AdvanceRounds(restRounds, eventBag, sleeping: true);
        if (TimeMode != TimeMode.TurnBased)
        {
            SetTimeMode(TimeMode.TurnBased);
            eventBag.AddEvent(new TimeModeChangedEvent(TimeMode.TurnBased, requester));
        }
        requester.StartTurn(this, eventBag);
        eventBag.Rested = true;
    }

    /// <summary>
    /// Removes what expired in the current map, when a round ends. The other maps wait until the party arrives (<see cref="ChangeMap"/>),
    /// as only the current one is synchronized.
    /// </summary>
    public void RemoveExpiredInhabitants(EventBag eventBag)
    {
        foreach (ExpiringInhabitant inhabitant in TakeExpiredInhabitants(CurrentMap))
        {
            eventBag.AddEvent(new InhabitantExpiredEvent(inhabitant));
        }
    }

    public List<ExpiringInhabitant> TakeExpiredInhabitants(TileMap map)
    {
        List<ExpiringInhabitant> expiredInhabitants = map.Inhabitants.Values.Select(x => x.Object)
                                                                            .OfType<ExpiringInhabitant>()
                                                                            .Where(x => CurrentRound >= x.ExpiresAtRound)
                                                                            .ToList();
        foreach (ExpiringInhabitant inhabitant in expiredInhabitants)
        {
            map.RemoveInhabitant(inhabitant);
        }

        return expiredInhabitants;
    }

    /// <summary>
    /// When a round is about to start, rotates the turn queue so the players play it first. In the middle of one nothing changes.
    /// </summary>
    public void MovePlayersFirst()
    {
        if (!_turnQueue.Characters.Any() || _turnQueue.CurrentIndex != 0 || _turnQueue.CurrentCharacterRemoved)
            return;

        if (_turnQueue.Current.TurnState is TurnState.WaitingForTurn)
            _turnQueue.MovePlayersFirst();
    }

    /// <summary>
    /// The players who play later than the current character in this round, in their order.
    /// </summary>
    public List<PlayerCharacter> GetPlayersAfterCurrent()
    {
        return _turnQueue.Characters.Skip(_turnQueue.CurrentIndex + 1).OfType<PlayerCharacter>().ToList();
    }

    /// <summary>
    /// Counts the round as played and gives the turn to the front of the queue, whoever was left to play it.
    /// </summary>
    public void StartNextRound(EventBag eventBag = null)
    {
        _turnQueue.StartRound();
        AdvanceRounds(1, eventBag ?? new EventBag());
    }

    /// <summary>
    /// Adds a character to the turn queue right after another one, which must be in the queue.
    /// </summary>
    public void AddCharacterAfter(Character character, Character previousCharacter)
    {
        _turnQueue.InsertCharacterAfter(character, previousCharacter);
    }

    /// <summary>
    /// Captures the whole game: every map reachable from the current one, every entity on them or referenced by another one,
    /// and the world's own state (players, turn order, round, faction hostility).
    /// </summary>
    public WorldState CaptureState()
    {
        return CaptureState(new StateCapture());
    }

    /// <summary>
    /// Captures the whole game with the given capture, which then also resolves references to the live objects it captured.
    /// </summary>
    public WorldState CaptureState(StateCapture capture)
    {
        capture.AddMaps(CurrentMap);
        foreach (PlayerCharacter player in _players)
        {
            capture.AddEntity(player);
        }

        WorldProgressState progress = CaptureProgress();
        return new WorldState(progress.CurrentMapId,
                              progress.CurrentRound,
                              progress.TimeMode,
                              _players.Select(x => x.Id).ToList(),
                              progress.TurnQueue,
                              progress.HostileFactions,
                              capture.Maps.ToList(),
                              capture.Entities.ToList())
        {
            Speed = progress.Speed,
        };
    }

    /// <summary>
    /// The current map, the round, the time mode, the turn queue, faction hostility and the speed.
    /// </summary>
    public WorldProgressState CaptureProgress()
    {
        List<FactionHostilityState> hostileFactions = _hostileFactions.SelectMany(x => x.Value.Select(target => new FactionHostilityState(x.Key, target)))
                                                                      .OrderBy(x => x.Faction)
                                                                      .ThenBy(x => x.TargetFaction)
                                                                      .ToList();

        return new WorldProgressState(CurrentMap.Id,
                                      CurrentRound,
                                      TimeMode,
                                      new TurnQueueState(_turnQueue.Characters.Select(x => x.Id).ToList(), _turnQueue.CurrentIndex, _turnQueue.CurrentCharacterRemoved),
                                      hostileFactions)
        {
            Speed = Speed,
        };
    }

    /// <summary>
    /// Sets the current map, the round, the time mode, the turn queue, faction hostility and the speed as they were captured.
    /// </summary>
    public void RestoreProgress(WorldProgressState progress, StateResolver resolver)
    {
        SetMap(resolver.ResolveMap(progress.CurrentMapId));
        _turnQueue.Restore(progress.TurnQueue.Characters.Select(x => (Character)resolver.ResolveEntity(x)).ToList(), progress.TurnQueue.CurrentIndex, progress.TurnQueue.CurrentCharacterRemoved);
        CurrentRound = progress.CurrentRound;
        SetTimeMode(progress.TimeMode);
        SetSpeed(progress.Speed);
        _hostileFactions.Clear();
        foreach (FactionHostilityState hostility in progress.HostileFactions)
        {
            SetFactionHostility(hostility.Faction, hostility.TargetFaction, new EventBag());
        }
    }

    /// <summary>
    /// Creates the world a <see cref="CaptureState()"/> captured. The registries aren't part of the state: they come from the game's content.
    /// </summary>
    public static World RestoreState(WorldState state, WorldProperties properties)
    {
        return RestoreState(new StateRestore(state.Maps, state.Entities), state, properties);
    }

    /// <summary>
    /// Creates the world with a restore of its maps and entities, which then keeps resolving references to them.
    /// </summary>
    public static World RestoreState(StateRestore restore, WorldState state, WorldProperties properties)
    {
        World world = new World(state.Players.Select(restore.GetEntity<PlayerCharacter>).ToList(), properties);
        world.RestoreProgress(new WorldProgressState(state.CurrentMapId, state.CurrentRound, state.TimeMode, state.TurnQueue, state.HostileFactions) { Speed = state.Speed }, restore);
        restore.BindAbilities(properties?.CharacterAbilities);
        return world;
    }

    public void RemoveCharacter(Character character)
    {
        _turnQueue.RemoveCharacter(character);
        CurrentMap.RemoveInhabitant(character);
    }
}
