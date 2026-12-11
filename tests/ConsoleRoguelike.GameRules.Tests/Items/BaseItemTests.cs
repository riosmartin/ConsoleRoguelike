namespace ConsoleRoguelike.GameRules.Tests.Items;

public class BaseItemTests
{
    private readonly EventBag _eventBag = new EventBag();

    [Fact]
    public void Constructor_AssignsValues()
    {
        Guid id = Guid.NewGuid();
        ItemCondition condition = new ItemCondition(40);
        ItemQuality quality = new ItemQuality(60);

        BaseItem item = new BaseItem(id, ItemCategory.WeaponSword, condition, quality, 2.5f, 80);

        Assert.Equal(id, item.Id);
        Assert.Equal(ItemCategory.WeaponSword, item.Category);
        Assert.Same(condition, item.Condition);
        Assert.Same(quality, item.Quality);
        Assert.Equal(2.5f, item.Weight);
        Assert.Equal(80, item.BaseValue);
        Assert.Equal(ItemRarity.Common, item.Rarity);
        Assert.Null(item.Enchantment);
        Assert.Empty(item.Mutators);
    }

    [Fact]
    public void Constructor_AssignsGivenRarity()
    {
        BaseItem item = TestItems.Create(rarity: ItemRarity.Epic);

        Assert.Equal(ItemRarity.Epic, item.Rarity);
    }

    [Fact]
    public void Constructor_NullCondition_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() => new BaseItem(Guid.NewGuid(), ItemCategory.Misc, null, new ItemQuality(0), 1f, 10));
    }

    [Theory]
    [InlineData(100, 0, 0, 100)]
    [InlineData(100, 100, 100, 200)]
    [InlineData(100, 50, 0, 125)]
    [InlineData(100, 0, 50, 125)]
    [InlineData(10, 30, 0, 11)]
    public void Value_AdjustsBaseValueByConditionAndQuality(int baseValue, int condition, int quality, int expected)
    {
        BaseItem item = TestItems.Create(baseValue, condition, quality);

        Assert.Equal(expected, item.Value);
    }

    [Fact]
    public void GetAdjustedValue_UsesTheItemConditionAndQuality()
    {
        BaseItem item = TestItems.Create(condition: 100, quality: 0);

        Assert.Equal(60, item.GetAdjustedValue(40));
    }

    [Fact]
    public void AlterCondition_ChangesConditionAndNotifiesSubscribers()
    {
        BaseItem item = TestItems.Create(condition: 50);
        int notifications = 0;
        item.OnConditionAltered += () => notifications++;

        item.AlterCondition(-20, _eventBag);

        Assert.Equal(30, item.Condition.CurrentValue);
        Assert.Equal(1, notifications);
    }

    [Fact]
    public void AlterCondition_IsClampedBetweenZeroAndMax()
    {
        BaseItem item = TestItems.Create(condition: 50);

        item.AlterCondition(500, _eventBag);
        Assert.Equal(100, item.Condition.CurrentValue);

        item.AlterCondition(-500, _eventBag);
        Assert.Equal(0, item.Condition.CurrentValue);
    }

    [Fact]
    public void AlterCondition_WithoutSubscribers_DoesNotThrow()
    {
        BaseItem item = TestItems.Create(condition: 50);

        item.AlterCondition(10, _eventBag);

        Assert.Equal(60, item.Condition.CurrentValue);
    }

    [Fact]
    public void AlterQuality_ChangesQualityAndNotifiesSubscribers()
    {
        BaseItem item = TestItems.Create(quality: 50);
        int notifications = 0;
        item.OnQualityAltered += () => notifications++;

        item.AlterQuality(15, _eventBag);

        Assert.Equal(65, item.Quality.CurrentValue);
        Assert.Equal(1, notifications);
    }

    [Fact]
    public void AlterQuality_WithoutSubscribers_DoesNotThrow()
    {
        BaseItem item = TestItems.Create(quality: 50);

        item.AlterQuality(-10, _eventBag);

        Assert.Equal(40, item.Quality.CurrentValue);
    }

    [Fact]
    public void SetEnchantment_AppliesEnchantmentAndTakesItsRarity()
    {
        BaseItem item = TestItems.Create();
        TestItemEnchantment enchantment = new TestItemEnchantment(ItemRarity.Rare);

        item.SetEnchantment(enchantment);

        Assert.Same(enchantment, item.Enchantment);
        Assert.Equal(ItemRarity.Rare, item.Rarity);
        Assert.Equal(new[] { item }, enchantment.AppliedTo);
    }

    [Fact]
    public void SetEnchantment_AlreadyEnchanted_ThrowsItemAlreadyEnchantedException()
    {
        BaseItem item = TestItems.Create();
        item.SetEnchantment(new TestItemEnchantment(ItemRarity.Uncommon));

        Assert.Throws<ItemAlreadyEnchantedException>(() => item.SetEnchantment(new TestItemEnchantment(ItemRarity.Rare)));
        Assert.Equal(ItemRarity.Uncommon, item.Rarity);
    }

    [Fact]
    public void SetEnchantment_NotApplicable_ThrowsInvalidEnchantmentException()
    {
        BaseItem item = TestItems.Create();
        TestItemEnchantment enchantment = new TestItemEnchantment(ItemRarity.Rare, _ => false);

        Assert.Throws<InvalidEnchantmentException>(() => item.SetEnchantment(enchantment));
        Assert.Null(item.Enchantment);
        Assert.Empty(enchantment.AppliedTo);
    }

    [Fact]
    public void SetRarity_ChangesRarity()
    {
        BaseItem item = TestItems.Create();

        item.SetRarity(ItemRarity.Unique);

        Assert.Equal(ItemRarity.Unique, item.Rarity);
    }

    [Fact]
    public void AddMutator_And_RemoveMutator_UpdateMutatorList()
    {
        BaseItem item = TestItems.Create();
        ValueMutator mutator = new ValueMutator(5);

        item.AddMutator(mutator);
        Assert.Equal(new[] { mutator }, item.Mutators);

        item.RemoveMutator(mutator);
        Assert.Empty(item.Mutators);
    }

    [Fact]
    public void AlterBaseValue_ChangesBaseValueAndValue()
    {
        BaseItem item = TestItems.Create(baseValue: 100);

        item.AlterBaseValue(-30);

        Assert.Equal(70, item.BaseValue);
        Assert.Equal(70, item.Value);
    }
}
