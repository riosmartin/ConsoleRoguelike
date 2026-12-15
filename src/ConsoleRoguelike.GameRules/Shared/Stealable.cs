using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.GameRules.Shared;

public interface Stealable : TileInhabitant, ItemCarrier
{
    public int StealthDetection { get; }

    /// <summary>
    /// The items that are offered to whoever tries to steal from it.
    /// </summary>
    public List<Item> GetStealableItems();
}