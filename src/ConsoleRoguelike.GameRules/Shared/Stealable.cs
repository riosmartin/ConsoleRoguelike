using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.GameRules.Shared;

public interface Stealable : TileInhabitant, ItemCarrier
{
    public int StealthDetection { get; }
}