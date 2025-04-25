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
    public World(TileMap currentMap, PlayerCharacter hero, WorldProperties properties)
    {
        CurrentMap = currentMap;

        Hero = hero;
        _turnQueue = new TurnQueue(CurrentMap.Inhabitants.Values.Where(x => x.Object is Character).Select(x => x.Object as Character).ToList(), 0);
        Properties = properties;
    }

    public Character CurrentCharacter()
    {
        return _turnQueue.Current;
    }

    public void AdvanceTurn()
    {
        _turnQueue.Advance();
        if (_turnQueue.CurrentIndex == 0)
            CurrentRound++;
    }

    public void RemoveCharacter(Character character)
    {
        _turnQueue.RemoveCharacter(character);
        CurrentMap.RemoveInhabitant(character);
    }
}