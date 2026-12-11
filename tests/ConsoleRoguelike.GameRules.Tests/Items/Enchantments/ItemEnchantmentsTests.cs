namespace ConsoleRoguelike.GameRules.Tests.Items.Enchantments;

public class ItemEnchantmentsTests
{
    private readonly Item _item = TestItems.Create();

    [Fact]
    public void Get_ReturnsEnchantmentsMatchingThePredicate()
    {
        TestItemEnchantment uncommon = new TestItemEnchantment(ItemRarity.Uncommon);
        TestItemEnchantment rare = new TestItemEnchantment(ItemRarity.Rare);
        ItemEnchantments enchantments = new ItemEnchantments(new List<ItemEnchantment> { uncommon, rare });

        List<ItemEnchantment> result = enchantments.Get(x => x.Rarity == ItemRarity.Rare);

        Assert.Equal(new[] { rare }, result);
    }

    [Fact]
    public void GetRandomApplicableEnchantment_ReturnsEnchantmentOfTheRequestedRarity()
    {
        TestItemEnchantment uncommon = new TestItemEnchantment(ItemRarity.Uncommon);
        TestItemEnchantment rare = new TestItemEnchantment(ItemRarity.Rare);
        ItemEnchantments enchantments = new ItemEnchantments(new List<ItemEnchantment> { uncommon, rare });

        Assert.Same(rare, enchantments.GetRandomApplicableEnchantment(_item, ItemRarity.Rare));
    }

    [Fact]
    public void GetRandomApplicableEnchantment_PicksAmongEveryApplicableEnchantmentOfThatRarity()
    {
        TestItemEnchantment first = new TestItemEnchantment(ItemRarity.Rare);
        TestItemEnchantment second = new TestItemEnchantment(ItemRarity.Rare);
        ItemEnchantments enchantments = new ItemEnchantments(new List<ItemEnchantment> { first, second });
        HashSet<ItemEnchantment> results = new HashSet<ItemEnchantment>();

        for (int i = 0; i < 500 && results.Count < 2; i++)
        {
            results.Add(enchantments.GetRandomApplicableEnchantment(_item, ItemRarity.Rare));
        }

        Assert.Equal(2, results.Count);
    }

    [Fact]
    public void GetRandomApplicableEnchantment_NoneOfThatRarity_FallsBackToTheNextLowerRarity()
    {
        TestItemEnchantment uncommon = new TestItemEnchantment(ItemRarity.Uncommon);
        TestItemEnchantment rare = new TestItemEnchantment(ItemRarity.Rare);
        ItemEnchantments enchantments = new ItemEnchantments(new List<ItemEnchantment> { uncommon, rare });

        Assert.Same(rare, enchantments.GetRandomApplicableEnchantment(_item, ItemRarity.Unique));
    }

    [Fact]
    public void GetRandomApplicableEnchantment_SkipsEnchantmentsThatCannotBeApplied()
    {
        TestItemEnchantment uncommon = new TestItemEnchantment(ItemRarity.Uncommon);
        TestItemEnchantment notApplicableEpic = new TestItemEnchantment(ItemRarity.Epic, _ => false);
        ItemEnchantments enchantments = new ItemEnchantments(new List<ItemEnchantment> { uncommon, notApplicableEpic });

        Assert.Same(uncommon, enchantments.GetRandomApplicableEnchantment(_item, ItemRarity.Epic));
    }

    [Fact]
    public void GetRandomApplicableEnchantment_NeverReturnsCommonEnchantments()
    {
        ItemEnchantments enchantments = new ItemEnchantments(new List<ItemEnchantment> { new TestItemEnchantment(ItemRarity.Common) });

        Assert.Throws<NoApplicableEnchantmentException>(() => enchantments.GetRandomApplicableEnchantment(_item, ItemRarity.Rare));
    }

    [Fact]
    public void GetRandomApplicableEnchantment_NoApplicableEnchantment_ThrowsNoApplicableEnchantmentException()
    {
        ItemEnchantments enchantments = new ItemEnchantments(new List<ItemEnchantment>
        {
            new TestItemEnchantment(ItemRarity.Uncommon, _ => false),
            new TestItemEnchantment(ItemRarity.Epic),
        });

        Assert.Throws<NoApplicableEnchantmentException>(() => enchantments.GetRandomApplicableEnchantment(_item, ItemRarity.Rare));
    }

    [Fact]
    public void GetRandomApplicableEnchantment_CommonMaxRarity_ThrowsNoApplicableEnchantmentException()
    {
        ItemEnchantments enchantments = new ItemEnchantments(new List<ItemEnchantment> { new TestItemEnchantment(ItemRarity.Uncommon) });

        Assert.Throws<NoApplicableEnchantmentException>(() => enchantments.GetRandomApplicableEnchantment(_item, ItemRarity.Common));
    }
}
