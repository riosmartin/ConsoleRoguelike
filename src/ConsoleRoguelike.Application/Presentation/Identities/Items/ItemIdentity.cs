using ConsoleRoguelike.Application.Presentation.Descriptors;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Items;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Items;

public class ItemIdentity
{
    public string Name { get; set; }
    public string Description { get; set; }
    [JsonConverter(typeof(DescriptorJsonConverter))]
    public Descriptor UseOnSelfDescriptor { get; set; }
    [JsonConverter(typeof(DescriptorJsonConverter))]
    public Descriptor UseOnTileDescriptor { get; set; }

    public string GetFullName(Item item)
    {
        string itemName = Name;
        if (item.Enchantment is not null)
        {
            ItemEnchantmentIdentity enchantmentIdentity = GameIdentities.Instance.ItemEnchantmentIdentityProvider.Get(item.Enchantment);
            itemName = enchantmentIdentity.AppendToItemName(null, itemName);
        }

        if (item is MadeOfMaterial madeOfMaterial)
        {
            MaterialIdentity materialIdentity = GameIdentities.Instance.MaterialIdentityProvider.Get(madeOfMaterial.Material);
            itemName = materialIdentity.AppendToItemName(null, itemName);
        }

        return StringParsing.SetColor(ColorExtensions.GetItemRarityColor(item.Rarity), itemName);
    }

    public string GetFullNameWithSymbol(Item item)
    {
        string itemName = Name;

        if (item.Enchantment is not null)
        {
            ItemEnchantmentIdentity enchantmentIdentity = GameIdentities.Instance.ItemEnchantmentIdentityProvider.Get(item.Enchantment);
            itemName = enchantmentIdentity.AppendToItemName(null, itemName);
        }

        if (item is MadeOfMaterial madeOfMaterial)
        {
            MaterialIdentity materialIdentity = GameIdentities.Instance.MaterialIdentityProvider.Get(madeOfMaterial.Material);
            itemName = materialIdentity.AppendToItemName(null, itemName);
        }

        ItemCategoryIdentity categoryIdentity = GameIdentities.Instance.ItemCategoryIdentityProvider.Get(item.Category);

        return StringParsing.SetColor(ColorExtensions.GetItemRarityColor(item.Rarity), $"{categoryIdentity.Symbol} {itemName}");
    }
}