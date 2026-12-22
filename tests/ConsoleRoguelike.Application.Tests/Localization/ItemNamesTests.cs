using ConsoleRoguelike.Application.Localization;
using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Items.Enchantments;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.Demo.Items.Instances.Armor.Light;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Axes;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;
using ConsoleRoguelike.Demo.Items.Materials;

namespace ConsoleRoguelike.Application.Tests.Localization;

/// <summary>
/// The names of every item that can exist, with each material or fabric and each enchantment, in Spanish.
/// </summary>
[Collection(SadConsoleCollection.Name)]
public class ItemNamesTests : IDisposable
{
    public ItemNamesTests()
    {
        GameTexts.Instance.SetLanguage("es");
    }

    public void Dispose()
    {
        GameTexts.Instance.SetLanguage("en");
    }

    private static string GetName(Item item)
    {
        return StringParsing.Parse(GameIdentities.Instance.ItemIdentityProvider.Get(item).GetFullName(item)).String;
    }

    private static List<(Item Item, string Name)> CreateAll()
    {
        List<ItemEnchantment> enchantments = DemoTypes.ConcreteTypesOf<ItemEnchantment>().Cast<object[]>().Select(x => (ItemEnchantment)Activator.CreateInstance((Type)x[0])).ToList();
        List<(Item, string)> names = new List<(Item, string)>();
        foreach (Type type in DemoTypes.ConcreteTypesOf<Item>().Cast<object[]>().Select(x => (Type)x[0]))
        {
            Item sample = DemoItemFactory.Create(type);
            List<Material> materials = sample is MadeOfMaterial ? Enum.GetValues<Material>().ToList() : new List<Material> { Material.Bronze };
            List<Fabric> fabrics = sample is MadeOfFabric ? Enum.GetValues<Fabric>().ToList() : new List<Fabric> { Fabric.Cloth };
            foreach (Material material in materials)
            foreach (Fabric fabric in fabrics)
            foreach (ItemEnchantment enchantment in enchantments.Where(x => x.CanBeAppliedTo(sample)).Prepend(null))
            {
                Item item = DemoItemFactory.Create(type, material: material, fabric: fabric);
                if (enchantment is not null)
                    item.SetEnchantment(enchantment);
                names.Add((item, GetName(item)));
            }
        }
        return names;
    }

    [Theory]
    [InlineData(typeof(LongSword), Material.Steel, typeof(ArcanistEnchantment), "Espada larga de acero arcana")]
    [InlineData(typeof(GreatSword), Material.Steel, typeof(ArcanistEnchantment), "Espadón de acero arcano")]
    [InlineData(typeof(HandAxe), Material.Steel, typeof(ArcanistEnchantment), "Hacha de mano de acero arcana")]
    [InlineData(typeof(Boots), Material.Iron, typeof(ScoutingEnchantment), "Botas de cuero de Vigía")]
    [InlineData(typeof(LongSword), Material.Bronze, typeof(GildedEnchantment), "Espada larga de bronce adornada")]
    [InlineData(typeof(GreatSword), Material.Iron, typeof(GildedEnchantment), "Espadón de hierro adornado")]
    [InlineData(typeof(HandAxe), Material.Iron, typeof(GildedEnchantment), "Hacha de mano de hierro adornada")]
    [InlineData(typeof(Gloves), Material.Iron, typeof(GildedEnchantment), "Guantes de cuero adornados")]
    [InlineData(typeof(Boots), Material.Iron, typeof(GildedEnchantment), "Botas de cuero adornadas")]
    public void Names_AgreeWithTheGenderOfTheItem(Type itemType, Material material, Type enchantmentType, string expectedName)
    {
        Item item = DemoItemFactory.Create(itemType, material: material, fabric: Fabric.Leather);
        item.SetEnchantment((ItemEnchantment)Activator.CreateInstance(enchantmentType));

        Assert.Equal(GlyphEncoder.Encode(expectedName), GetName(item));
    }

    [Theory]
    [InlineData(typeof(LongSword), "una Espada larga de hierro")]
    [InlineData(typeof(GreatSword), "un Espadón de hierro")]
    [InlineData(typeof(HandAxe), "un Hacha de mano de hierro")]
    [InlineData(typeof(Gloves), "unos Guantes de cuero")]
    [InlineData(typeof(Boots), "unas Botas de cuero")]
    public void Articles_AgreeWithTheGenderOfTheItem(Type itemType, string expected)
    {
        Item item = DemoItemFactory.Create(itemType, material: Material.Iron, fabric: Fabric.Leather);
        LocalizedName name = GameIdentities.Instance.ItemIdentityProvider.Get(item).GetLocalizedFullName(item) with { Text = GetName(item) };

        Assert.Equal(GlyphEncoder.Encode($"Agarraste {expected}"), GameTexts.Instance.Get("log-item-picked-up", ("item", name)));
    }

    /// <summary>
    /// The title of the details always has the whole name, at least with the symbol before it.
    /// </summary>
    [Fact]
    public void EveryName_FitsInTheDetails()
    {
        Assert.All(CreateAll(), x =>
        {
            List<string> lines = ("* " + x.Name).SplitElegantly(ListDetailsWriterUtils.DefaultLabelWidth);
            Assert.InRange(lines.Count, 1, 2);
            Assert.All(lines, line => Assert.InRange(line.Length, 1, ListDetailsWriterUtils.DefaultLabelWidth));
        });
    }

    /// <summary>
    /// The widths of the lists: buying, selling and stealing (42), the inventory and the loot (53), and the starter equipment (60).
    /// A name longer than its cell ends in "...".
    /// </summary>
    [Theory]
    [InlineData(20)]
    [InlineData(42)]
    [InlineData(53)]
    [InlineData(60)]
    public void Lists_ShortenOnlyTheNamesLongerThanTheirCell(int width)
    {
        InventoryItemNameColumn column = new InventoryItemNameColumn(width, new Hero(Guid.NewGuid(), "Hero", 100));

        //Each name has the symbol of its category and a space before.
        foreach ((Item item, string name) in CreateAll())
        {
            AssertFits(column.GetParentContent(new ItemStack(item)).String, name, width);
            AssertFits(column.GetChildContent(item).String, name, width - 2);
        }
    }

    private static void AssertFits(string content, string name, int cellWidth)
    {
        Assert.InRange(content.Length, 1, cellWidth);
        Assert.Equal(name.Length + 2 > cellWidth, content.EndsWith("..."));
        if (name.Length + 2 <= cellWidth)
            Assert.Equal(name, content.Substring(2).TrimEnd(' '));
    }

    [Fact]
    public void Lists_ShortenTheStacksLongerThanTheirCell()
    {
        ItemStack stack = new ItemStack(DemoItemFactory.Create(typeof(HandAxe)));
        stack.AddItem(DemoItemFactory.Create(typeof(HandAxe)));
        Hero hero = new Hero(Guid.NewGuid(), "Hero", 100);

        Assert.EndsWith("2 Hachas de mano", new InventoryItemNameColumn(42, hero).GetParentContent(stack).String.TrimEnd(' '));
        Assert.EndsWith("2 Hachas...", new InventoryItemNameColumn(13, hero).GetParentContent(stack).String);
    }

    [Fact]
    public void CitizensAndGuards_HaveTheWordsOfTheirGender()
    {
        string Article(TileInhabitant inhabitant)
        {
            return GameTexts.Instance.Get("log-character-in-the-way", ("character", GameIdentities.Instance.TileInhabitantIdentityProvider.GetLocalizedFullName(inhabitant)));
        }

        Assert.StartsWith("La Ciudadana Ana", Article(new ConsoleRoguelike.Demo.Characters.FemaleCitizen(Guid.NewGuid(), "Ana")));
        Assert.StartsWith("El Ciudadano Leo", Article(new ConsoleRoguelike.Demo.Characters.Citizen(Guid.NewGuid(), "Leo")));
        Assert.StartsWith("El Guardia Tom", Article(new ConsoleRoguelike.Demo.Characters.SentryGuard(Guid.NewGuid(), "Tom")));
    }
}
