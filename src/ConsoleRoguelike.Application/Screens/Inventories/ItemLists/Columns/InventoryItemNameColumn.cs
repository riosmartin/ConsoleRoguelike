using ConsoleRoguelike.Application.Presentation.Identities.Character.Skills;
using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.StringParser;
using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Application.Shared;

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
        ItemCategoryIdentity itemCategoryIdentity = GameIdentities.Instance.ItemCategoryIdentityProvider.Get(parent.ItemCategory);
        ItemIdentity itemIdentity = GameIdentities.Instance.ItemIdentityProvider.Get(parent.Children.FirstOrDefault());
       
        string rawText = parent.Count() == 1 ? $" {itemCategoryIdentity.GetSymbolString()} {StringAlignment.Left(itemIdentity.Name, Width - 2)}" : $" {itemCategoryIdentity.GetSymbolString()} {StringAlignment.Left($"{parent.Count()} {itemIdentity.Name}s", Width - 3)}";
        return _parser.Parse(rawText);
    }

    public ColoredString GetChildContent(Item child)
    {
        ItemCategoryIdentity itemCategoryIdentity = GameIdentities.Instance.ItemCategoryIdentityProvider.Get(child.Category);
        ItemIdentity itemIdentity = GameIdentities.Instance.ItemIdentityProvider.Get(child);
        string equippedString = $"{(child is Equipment equipment && _owner.LocateEquipment(equipment) is not null ? "(E) " : "")}";
        return _parser.Parse($"{itemCategoryIdentity.GetSymbolString()} {StringAlignment.Left($"{equippedString}{itemIdentity.Name}", Width - 5)}");
    }
}