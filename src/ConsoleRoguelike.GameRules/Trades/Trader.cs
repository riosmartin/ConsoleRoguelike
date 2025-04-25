using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Trading;

public interface Trader : ItemCarrier
{
    public float Bartering { get; }
}