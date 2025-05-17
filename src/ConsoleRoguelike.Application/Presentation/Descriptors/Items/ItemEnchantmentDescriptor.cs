using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Application.Presentation.Descriptors.Items;

public class ItemEnchantmentDescriptor : Descriptor
{
    private static readonly string ItemNameToken = "{ItemName}";
    public ItemEnchantmentDescriptor(string template) : base(template, typeof(Item))
    {

    }

    protected override string BuildDescription(Character character, object element)
    {
        Item item = (Item)element;
        ItemIdentity itemIdentity = GameIdentities.Instance.ItemIdentityProvider.Get(item);
        return _template.Replace(ItemNameToken, $"{itemIdentity.Name}", StringComparison.OrdinalIgnoreCase);
    }
}