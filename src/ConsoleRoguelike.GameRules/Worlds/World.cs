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
    }
}