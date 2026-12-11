using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.GameRules.Worlds;

public class World
{
    private readonly TurnQueue _turnQueue;
    public TileMap CurrentMap { get; private set; }
    public PlayerCharacter Hero { get; private set; }
    public WorldProperties Properties { get; private set; }
    public int CurrentRound { get; private set; }
    public bool IsHeroDead { get; private set; }
    public World(PlayerCharacter hero, WorldProperties properties)
    {
        Hero = hero;
        _turnQueue = new TurnQueue(new List<Character>(), 0);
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
    /// stay there without playing turns until the hero comes back.
    /// </summary>
    /// <returns>The position where the hero was placed.</returns>
    public Point ChangeMap(TileMap destinationMap, Point destinationPosition)
    {
        Point position = destinationMap.GetNearestFreePosition(destinationPosition);
        if (position == Point.None)
            throw new Exception("Tried to change to a map without free tiles to place the hero");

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