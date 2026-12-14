using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.Application.Presentation.Identities.Items;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;

public class InventoryItemNameColumn : ListColumn<ItemStack, Item>
{
    private readonly Humanoid _owner;
    public int Width { get; }

    public InventoryItemNameColumn(int width, Humanoid owner)
    {
        Width = width;
        _owner = owner;
    }

    public ColoredString GetHeader()
    {
        return StringParsing.Parse(StringAlignment.Center(GameTexts.Instance.Get("ui-column-item"), Width));
    }

    public ColoredString GetParentContent(ItemStack parent)
    {
        ItemCategoryIdentity itemCategoryIdentity = GameIdentities.Instance.ItemCategoryIdentityProvider.Get(parent.ItemCategory);
        ItemIdentity itemIdentity = GameIdentities.Instance.ItemIdentityProvider.Get(parent.Children.FirstOrDefault());
        if (parent.Count() == 1)
            return GetItemContent(parent.Children.First(), Width);
        
        string rawText = $"{itemCategoryIdentity.GetSymbolString()} {StringAlignment.Left(GameTexts.Instance.Get("ui-item-stack", ("count", parent.Count()), ("item", itemIdentity.GetName(parent.Count()))), Width - 3)}";
        return StringParsing.Parse(rawText).Fit(Width);
    }

    //The row of an item inside a stack starts two cells later, so its cell has two less.
    public ColoredString GetChildContent(Item child)
    {
        return GetItemContent(child, Width - 2);
    }

    //A name longer than its cell ends in "...". The details of the item show it whole.
    private ColoredString GetItemContent(Item child, int cellWidth)
    {
        ItemCategoryIdentity itemCategoryIdentity = GameIdentities.Instance.ItemCategoryIdentityProvider.Get(child.Category);
        ItemIdentity itemIdentity = GameIdentities.Instance.ItemIdentityProvider.Get(child);
        string itemName = itemIdentity.GetFullName(child);
        string equippedString = $"{(child is Equipment equipment && _owner.LocateEquipment(equipment) is not null ? $"{GameTexts.Instance.Get("ui-equipped-mark")} " : "")}";
        return StringParsing.Parse(StringParsing.SetColor(ColorExtensions.GetItemRarityColor(child.Rarity), $"{itemCategoryIdentity.GetSymbolString()} {StringAlignment.Left($"{equippedString}{itemName}", Width - 6)}")).Fit(cellWidth);
    }
}