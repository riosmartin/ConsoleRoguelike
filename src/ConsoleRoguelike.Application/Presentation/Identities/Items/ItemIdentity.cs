using ConsoleRoguelike.Application.Presentation.Descriptors;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Items;
using Newtonsoft.Json;

namespace ConsoleRoguelike.Application.Presentation.Identities.Items;

public class ItemIdentity
{
    public string NameKey { get; set; }
    public string DescriptionKey { get; set; }

    /// <summary>
    /// What using it as a source to craft does to it. Only for the items that are spent.
    /// </summary>
    public string CraftingUseKey { get; set; }
    [JsonConverter(typeof(DescriptorJsonConverter))]
    public Descriptor UseOnSelfDescriptor { get; set; }
    [JsonConverter(typeof(DescriptorJsonConverter))]
    public Descriptor UseOnTileDescriptor { get; set; }

    [JsonIgnore]
    public string Name => GetName(1);
    [JsonIgnore]
    public string Description => GameTexts.Instance.Get(DescriptionKey);

    [JsonIgnore]
    public string CraftingUse => CraftingUseKey is null ? null : GameTexts.Instance.Get(CraftingUseKey);

    /// <summary>
    /// See <see cref="GameTexts.GetGender"/>.
    /// </summary>
    [JsonIgnore]
    public string Gender => GameTexts.Instance.GetGender(NameKey);

    /// <summary>
    /// The name as it is written for an amount of items: "Apple", "Apples".
    /// </summary>
    public string GetName(int count)
    {
        return GameTexts.Instance.Get(NameKey, ("count", count));
    }

    /// <summary>
    /// The name alone, to be used in a sentence.
    /// </summary>
    public LocalizedName GetLocalizedName()
    {
        return new LocalizedName(Name, Gender, Name[0]);
    }

    /// <summary>
    /// The <see cref="GetFullNameWithSymbol"/> of an item, to be used in a sentence.
    /// </summary>
    public LocalizedName GetLocalizedFullName(Item item)
    {
        return new LocalizedName(GetFullNameWithSymbol(item), Gender, ComposeName(item)[0]);
    }

    public string GetFullName(Item item)
    {
        return StringParsing.SetColor(ColorExtensions.GetItemRarityColor(item.Rarity), ComposeName(item));
    }

    public string GetFullNameWithSymbol(Item item)
    {
        ItemCategoryIdentity categoryIdentity = GameIdentities.Instance.ItemCategoryIdentityProvider.Get(item.Category);
        return StringParsing.SetColor(ColorExtensions.GetItemRarityColor(item.Rarity), $"{categoryIdentity.Symbol} {ComposeName(item)}");
    }

    //The enchantment goes after the material or fabric, which reads well in every language: "Steel Long Sword of the Arcanist",
    //"Yelmo de acero del Archimago".
    private string ComposeName(Item item)
    {
        string itemName = Name;
        string gender = Gender;

        if (item is MadeOfMaterial madeOfMaterial)
        {
            MaterialIdentity materialIdentity = GameIdentities.Instance.MaterialIdentityProvider.Get(madeOfMaterial.Material);
            itemName = materialIdentity.AppendToItemName(itemName, gender);
        }

        if (item is MadeOfFabric madeOfFabric)
        {
            FabricIdentity fabricIdentity = GameIdentities.Instance.FabricIdentityProvider.Get(madeOfFabric.Fabric);
            itemName = fabricIdentity.AppendToItemName(itemName, gender);
        }

        if (item.Enchantment is not null)
        {
            ItemEnchantmentIdentity enchantmentIdentity = GameIdentities.Instance.ItemEnchantmentIdentityProvider.Get(item.Enchantment);
            itemName = enchantmentIdentity.AppendToItemName(itemName, gender);
        }

        return itemName;
    }
}
