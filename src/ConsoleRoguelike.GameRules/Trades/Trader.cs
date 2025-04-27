using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.GameRules.Trades;

public interface Trader : ItemCarrier, Stealable
{
    public float Bartering { get; }
}