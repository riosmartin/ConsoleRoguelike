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
        return StringParsing.Parse(StringAlignment.Center("Item", Width));
    }

    public ColoredString GetParentContent(ItemStack parent)
    {
        ItemCategoryIdentity itemCategoryIdentity = GameIdentities.Instance.ItemCategoryIdentityProvider.Get(parent.ItemCategory);
        ItemIdentity itemIdentity = GameIdentities.Instance.ItemIdentityProvider.Get(parent.Children.FirstOrDefault());
        if (parent.Count() == 1)
            return GetChildContent(parent.Children.First());
        
        string rawText = $"{itemCategoryIdentity.GetSymbolString()} {StringAlignment.Left($"{parent.Count()} {itemIdentity.Name}s", Width - 3)}";
        return StringParsing.Parse(rawText);
    }

    public ColoredString GetChildContent(Item child)
    {
        ItemCategoryIdentity itemCategoryIdentity = GameIdentities.Instance.ItemCategoryIdentityProvider.Get(child.Category);
        ItemIdentity itemIdentity = GameIdentities.Instance.ItemIdentityProvider.Get(child);
        string itemName = itemIdentity.Name;
        if (child.Enchantment is not null)
        {
            ItemEnchantmentIdentity enchantmentIdentity = GameIdentities.Instance.ItemEnchantmentIdentityProvider.Get(child.Enchantment);
            itemName = enchantmentIdentity.NameDescriptor.GetDescription(null, child);
        }
        string equippedString = $"{(child is Equipment equipment && _owner.LocateEquipment(equipment) is not null ? "(E) " : "")}";
        return StringParsing.Parse(StringParsing.SetColor(ColorExtensions.GetItemRarityColor(child.Rarity), $"{itemCategoryIdentity.GetSymbolString()} {StringAlignment.Left($"{equippedString}{itemName}", Width - 6)}"));
    }
}