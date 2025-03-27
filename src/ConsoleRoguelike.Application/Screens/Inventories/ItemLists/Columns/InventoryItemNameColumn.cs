using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.StringParser;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;

public class InventoryItemNameColumn : ListColumn<ItemStack, Item>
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

    public ColoredString GetParentContent(ItemStack parent)
    {
        if (parent.Count() == 1)
            return _parser.Parse($"{StringAlignment.Left($"{parent.Name}", Width)}");
        else
            return _parser.Parse($"{StringAlignment.Left($"{parent.Count()} {parent.Name}{(parent.Count() > 1 ? "s" : "")}", Width)}");
    }

    public ColoredString GetChildContent(Item child)
    {
        string equippedString = $"{(child is Equipment equipment && _owner.LocateEquipment(equipment) is not null ? "(E) " : "")}";
        return _parser.Parse($"{StringAlignment.Left($"{equippedString}{child.GetType().Name}", Width -  2)}");
    }
}