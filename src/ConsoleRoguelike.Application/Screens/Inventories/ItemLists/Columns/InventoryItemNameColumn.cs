using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.StringParser;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;

public class InventoryItemNameColumn : ItemListColumn
{
    private readonly IParser _parser;
    private readonly Humanoid _owner;
    public int Width { get; }

    public InventoryItemNameColumn(int width, Humanoid owner)
    {
        Width = width;
        _owner = owner;
        _parser = new Default();
    }

    public ColoredString GetHeader()
    {
        return _parser.Parse(StringAlignment.Center("Item", Width));
    }

    public ColoredString GetItemContent(Item item, bool shortVersion)
    {
        string equippedString = $"{(item is Equipment equipment && _owner.LocateEquipment(equipment) is not null ? "(E) " : "")}";
        return _parser.Parse($"{StringAlignment.Left($"{equippedString}{item.GetType().Name}", Width - (shortVersion ? 2 : 0))}");
    }

    public ColoredString GetStackContent(ItemStack itemStack)
    {
        return _parser.Parse($"{StringAlignment.Left($"{itemStack.Count()} {itemStack.Name}{(itemStack.Count() > 1 ? "s" : "")}", Width)}");
    }
}