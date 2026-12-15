using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Trades;

public interface Trader : ItemCarrier, Stealable
{
    public float Bartering { get; }

    /// <summary>
    /// The items it offers when someone buys from it.
    /// </summary>
    public List<Item> GetItemsForSale();

    /// <summary>
    /// Whether it trades that kind of item. What it doesn't buy isn't offered to be sold to it.
    /// </summary>
    public bool Buys(Item item);

    /// <summary>
    /// Whether it doesn't serve that customer at all.
    /// </summary>
    public bool RefusesService(Character customer, World world);
}