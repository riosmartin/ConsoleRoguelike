using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.GameRules;

public class World
{
    public TileMap CurrentMap;
    public Hero Hero;
    public TurnQueue TurnQueue { get; private set; }
    public World(TileMap currentMap, Hero hero)
    {
        CurrentMap = currentMap;
        
        Hero = hero;
        TurnQueue = new TurnQueue(CurrentMap.Inhabitants.Values.Where(x => x.Object is Character).Select(x => x.Object as Character).ToList(), 0);
    }

    public void RemoveCharacter(Character character)
    {
        TurnQueue.RemoveCharacter(character);
        CurrentMap.RemoveInhabitant(character);
    }
}