using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.Demo.Worlds;

public interface MapGenerator
{
    public TileMap Generate();
}