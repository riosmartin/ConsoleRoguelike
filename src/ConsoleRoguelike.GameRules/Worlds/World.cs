using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Factions;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.GameRules.Worlds;

public class World
{
    private readonly TurnQueue _turnQueue;
    private readonly Dictionary<CharacterFaction, HashSet<CharacterFaction>> _hostileFactions;
    public TileMap CurrentMap { get; private set; }
    public PlayerCharacter Hero { get; private set; }
    public WorldProperties Properties { get; private set; }
    public int CurrentRound { get; private set; }
    public bool IsHeroDead { get; private set; }
    public World(PlayerCharacter hero, WorldProperties properties)
    {
        Hero = hero;
        _turnQueue = new TurnQueue(new List<Character>(), 0);
        _hostileFactions = new Dictionary<CharacterFaction, HashSet<CharacterFaction>>();
        Properties = properties;
    }

    public void SetMap(TileMap tileMap)
    {
        CurrentMap = tileMap;
    }

    public void Initialize()
    {
        _turnQueue.SetCharacters(CurrentMap.Inhabitants.Values.Where(x => x.Object is Character).Select(x => x.Object as Character).ToList());
        UpdateVisibility();
    }

    /// <summary>
    /// Takes the hero to another map, to the given position or the nearest free one. The characters of the previous map
    /// stay there without playing turns until the hero comes back, and the hostility between them ends.
    /// </summary>
    /// <returns>The position where the hero was placed.</returns>
    public Point ChangeMap(TileMap destinationMap, Point destinationPosition)
    {
        Point position = destinationMap.GetNearestFreePosition(destinationPosition);
        if (position == Point.None)
            throw new Exception("Tried to change to a map without free tiles to place the hero");

        foreach (Character character in CurrentMap.Inhabitants.Values.Select(x => x.Object).OfType<Character>())
        {
            character.OnPlayerLeftMap();
        }

        CurrentMap.RemoveInhabitant(Hero);
        destinationMap.AddInhabitant(Hero, position);
        SetMap(destinationMap);

        //The hero changes map during its turn, so it must still be the current character.
        List<Character> characters = new List<Character> { Hero };
        characters.AddRange(CurrentMap.Inhabitants.Values.Select(x => x.Object).OfType<Character>().Where(x => x.Id != Hero.Id));
        _turnQueue.SetCharacters(characters);
        UpdateVisibility();

        return position;
    }

    /// <summary>
    /// Updates which tiles of the current map the hero sees. Once the hero is dead, the last view is kept.
    /// </summary>
    public void UpdateVisibility()
    {
        if (!CurrentMap.InhabitantExists(Hero))
            return;

        CurrentMap.SetVisibleTiles(CurrentMap.GetFieldOfView(CurrentMap.GetInhabitantPosition(Hero), Hero.VisionRange));
    }

    /// <summary>
    /// Whether the character sees a tile of the current map from where it is, with its own vision range.
    /// </summary>
    public bool CanSee(Character character, Point position)
    {
        return CurrentMap.GetFieldOfView(CurrentMap.GetInhabitantPosition(character), character.VisionRange).Contains(position);
    }

    /// <summary>
    /// The other characters of the current map that the character sees from where it is.
    /// </summary>
    public List<Character> GetVisibleCharacters(Character character)
    {
        HashSet<Point> visibleTiles = CurrentMap.GetFieldOfView(CurrentMap.GetInhabitantPosition(character), character.VisionRange);

        return CurrentMap.Inhabitants.Values.Where(x => visibleTiles.Contains(x.Position))
                                            .Select(x => x.Object)
                                            .OfType<Character>()
                                            .Where(x => x.Id != character.Id)
                                            .ToList();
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

    public void AdvanceTurn()
    {
        if (_turnQueue.Advance())
            CurrentRound++;
    }

    public void RemoveCharacter(Character character)
    {
        _turnQueue.RemoveCharacter(character);
        CurrentMap.RemoveInhabitant(character);

        if (character.Id == Hero.Id)
            IsHeroDead = true;
    }
}