using ConsoleRoguelike.Application.Presentation.Descriptors.Items;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Identities.Items;

public class ItemEnchantmentIdentity
{
    private readonly ItemNameDescriptor _itemNameDescriptor;

    public string ItemNameTemplate { get; set; }
    
    public ItemEnchantmentIdentity(string itemNameTemplate)
    {
        ItemNameTemplate = itemNameTemplate ?? throw new ArgumentNullException(nameof(itemNameTemplate));
        _itemNameDescriptor = new ItemNameDescriptor(ItemNameTemplate);
    }

    public string AppendToItemName(Character character, string itemName)
    {
        return _itemNameDescriptor.GetDescription(character, itemName);
    }
}