using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Items.Enchantments;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Items.Factories;

public class DemoItemFactory
{
    private List<ItemEnchantment> _enchantments;
    private List<Item> _items;

    public Item CreateItem(Type itemType, ItemCondition condition, ItemQuality quality)
    {
        return (Item)Activator.CreateInstance(itemType, condition, quality);
    }
}