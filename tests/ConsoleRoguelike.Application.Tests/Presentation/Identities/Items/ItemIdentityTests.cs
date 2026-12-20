using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.Demo.Items.Enchantments;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.Demo.Items.Instances.Armor.Light;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Wands;

namespace ConsoleRoguelike.Application.Tests.Presentation.Identities.Items;

/// <summary>
/// How <see cref="ItemIdentity"/> composes the displayed item name from the real identities (enchantment, material, rarity, category).
/// </summary>
public class ItemIdentityTests
{
    private static readonly GameIdentities Identities = GameIdentities.Instance;

    private static string Colored(Item item, string text)
    {
        return StringParsing.SetColor(ColorExtensions.GetItemRarityColor(item.Rarity), text);
    }

    [Fact]
    public void GetFullName_PlainItem_IsItsNameInTheRarityColor()
    {
        Item apple = DemoItemFactory.Create(typeof(Apple));

        Assert.Equal(Colored(apple, "Apple"), Identities.ItemIdentityProvider.Get(apple).GetFullName(apple));
    }

    [Theory]
    [InlineData(Material.Bronze, "Bronze Long Sword")]
    [InlineData(Material.Iron, "Iron Long Sword")]
    [InlineData(Material.Steel, "Steel Long Sword")]
    public void GetFullName_MaterialItem_IncludesTheMaterial(Material material, string expectedName)
    {
        Item sword = DemoItemFactory.Create(typeof(LongSword), material: material);

        Assert.Equal(Colored(sword, expectedName), Identities.ItemIdentityProvider.Get(sword).GetFullName(sword));
    }

    [Fact]
    public void GetFullName_EnchantedItem_IncludesTheEnchantmentAfterTheMaterialAndUsesItsRarityColor()
    {
        Item sword = DemoItemFactory.Create(typeof(LongSword), material: Material.Steel);
        sword.SetEnchantment(new ArcanistEnchantment());

        string fullName = Identities.ItemIdentityProvider.Get(sword).GetFullName(sword);

        Assert.Equal(StringParsing.SetColor(ColorExtensions.GetItemRarityColor(ItemRarity.Uncommon), "Steel Long Sword of the Arcanist"), fullName);
    }

    [Fact]
    public void GetFullName_PrefixEnchantment_IsPlacedBeforeTheMaterial()
    {
        Item sword = DemoItemFactory.Create(typeof(LongSword), material: Material.Bronze);
        sword.SetEnchantment(new GildedEnchantment());

        Assert.Equal(Colored(sword, "Gilded Bronze Long Sword"), Identities.ItemIdentityProvider.Get(sword).GetFullName(sword));
    }

    [Theory]
    [InlineData(typeof(Apple), 1, "Apple")]
    [InlineData(typeof(Apple), 3, "Apples")]
    [InlineData(typeof(RedBerry), 2, "Red Berries")]
    [InlineData(typeof(Gloves), 1, "Gloves")]
    [InlineData(typeof(Gloves), 2, "Gloves")]
    public void GetName_AgreesWithTheAmount(Type itemType, int count, string expectedName)
    {
        Assert.Equal(expectedName, Identities.ItemIdentityProvider.Get(DemoItemFactory.Create(itemType)).GetName(count));
    }

    [Theory]
    [InlineData(typeof(Gloves), "plural")]
    [InlineData(typeof(Apple), "none")]
    public void Gender_InEnglish_OnlyTellsTheNamesThatAreAlwaysPlural(Type itemType, string expectedGender)
    {
        Assert.Equal(expectedGender, Identities.ItemIdentityProvider.Get(DemoItemFactory.Create(itemType)).Gender);
    }

    [Fact]
    public void GetFullNameWithSymbol_PrefixesTheCategorySymbol()
    {
        Item sword = DemoItemFactory.Create(typeof(LongSword), material: Material.Iron);
        char symbol = Identities.ItemCategoryIdentityProvider.Get(ItemCategory.WeaponSword).Symbol;

        Assert.Equal(Colored(sword, $"{symbol} Iron Long Sword"), Identities.ItemIdentityProvider.Get(sword).GetFullNameWithSymbol(sword));
    }

    [Fact]
    public void GetFullNameWithSymbol_EnchantedItem_IncludesTheEnchantment()
    {
        Item sword = DemoItemFactory.Create(typeof(LongSword), material: Material.Iron);
        sword.SetEnchantment(new ArcanistEnchantment());
        char symbol = Identities.ItemCategoryIdentityProvider.Get(ItemCategory.WeaponSword).Symbol;

        Assert.Equal(Colored(sword, $"{symbol} Iron Long Sword of the Arcanist"), Identities.ItemIdentityProvider.Get(sword).GetFullNameWithSymbol(sword));
    }

    [Fact]
    public void GetFullName_FabricItem_IncludesTheFabric()
    {
        Item vest = DemoItemFactory.Create(typeof(Vest), fabric: Fabric.Leather);

        Assert.Equal(Colored(vest, "Leather Vest"), Identities.ItemIdentityProvider.Get(vest).GetFullName(vest));
    }

    [Fact]
    public void GetFullNameWithSymbol_FabricItem_IncludesTheFabricAfterTheSymbol()
    {
        Item vest = DemoItemFactory.Create(typeof(Vest), fabric: Fabric.Hardleather);
        char symbol = Identities.ItemCategoryIdentityProvider.Get(vest.Category).Symbol;

        Assert.Equal(Colored(vest, $"{symbol} Hardleather Vest"), Identities.ItemIdentityProvider.Get(vest).GetFullNameWithSymbol(vest));
    }

    [Theory]
    [InlineData(typeof(EmptyFlask), "Empty Flask")]
    [InlineData(typeof(InertWand), "Inert Wand")]
    public void GetFullNameWithSymbol_ItemsGivenDuringPlay_UseTheMiscCategorySymbol(Type itemType, string expectedName)
    {
        Item item = DemoItemFactory.Create(itemType);

        string fullName = Identities.ItemIdentityProvider.Get(item).GetFullNameWithSymbol(item);

        Assert.Equal(Colored(item, $"{(char)5} {expectedName}"), fullName);
    }
}
