using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.GameRules.Trades;

public interface Trader : ItemCarrier
{
    public int Bartering { get; }
}