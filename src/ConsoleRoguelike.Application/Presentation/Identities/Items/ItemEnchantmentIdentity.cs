namespace ConsoleRoguelike.Application.Presentation.Identities.Items;

public class ItemEnchantmentIdentity
{
    private readonly string _itemNameTemplateKey;

    public ItemEnchantmentIdentity(string itemNameTemplateKey)
    {
        _itemNameTemplateKey = itemNameTemplateKey ?? throw new ArgumentNullException(nameof(itemNameTemplateKey));
    }

    /// <param name="gender">The <see cref="ItemIdentity.Gender"/> of the item, for the languages where the name agrees with it.</param>
    public string AppendToItemName(string itemName, string gender)
    {
        return GameTexts.Instance.Get(_itemNameTemplateKey, ("itemName", itemName), ("gender", gender));
    }
}
