namespace ConsoleRoguelike.Application.Presentation.Identities.Items;

public class MaterialIdentity
{
    private readonly string _nameKey;
    private readonly string _itemNameTemplateKey;

    public string Name => GameTexts.Instance.Get(_nameKey);

    public MaterialIdentity(string nameKey, string itemNameTemplateKey)
    {
        _nameKey = nameKey ?? throw new ArgumentNullException(nameof(nameKey));
        _itemNameTemplateKey = itemNameTemplateKey ?? throw new ArgumentNullException(nameof(itemNameTemplateKey));
    }

    /// <param name="gender">The <see cref="ItemIdentity.Gender"/> of the item, for the languages where the name agrees with it.</param>
    public string AppendToItemName(string itemName, string gender)
    {
        return GameTexts.Instance.Get(_itemNameTemplateKey, ("itemName", itemName), ("gender", gender));
    }
}
