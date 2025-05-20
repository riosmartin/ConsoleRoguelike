using ConsoleRoguelike.Application.Presentation.Descriptors.Items;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Presentation.Identities.Items;

public class MaterialIdentity
{
    private readonly ItemNameDescriptor _itemNameDescriptor;
    public string Name { get; set; }
    public string ItemNameTemplate { get; set; }

    public MaterialIdentity(string name, string itemNameTemplate)
    {
        Name = name ?? throw new ArgumentNullException(nameof(name));
        ItemNameTemplate = itemNameTemplate ?? throw new ArgumentNullException(nameof(itemNameTemplate));
        _itemNameDescriptor = new ItemNameDescriptor(ItemNameTemplate);
    }

    public string AppendToItemName(Character character, string itemName)
    {
        return _itemNameDescriptor.GetDescription(character, itemName);
    }
}