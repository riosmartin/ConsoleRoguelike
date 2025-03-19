using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.GameRules.Trades;

public interface TradeStand : TileInhabitant
{
    public Character Owner { get; }
    public List<Item> GetWares();
    public void RemoveItem(Item item);
    public void AddItem(Item item);
    public bool Contains(Item item);
}