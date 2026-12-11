namespace ConsoleRoguelike.GameRules.Tests.Items;

public class GoldPouchTests
{
    private readonly GoldPouch _goldPouch = new GoldPouch(Guid.NewGuid(), 42);

    [Fact]
    public void Constructor_AssignsIdAndAmount()
    {
        Guid id = Guid.NewGuid();

        GoldPouch goldPouch = new GoldPouch(id, 15);

        Assert.Equal(id, goldPouch.Id);
        Assert.Equal(15, goldPouch.BaseValue);
        Assert.Equal(15, goldPouch.Value);
    }

    [Fact]
    public void Properties_DescribeAWeightlessGoldItem()
    {
        Assert.Equal(0f, _goldPouch.Weight);
        Assert.Equal(ItemCategory.ValuableGold, _goldPouch.Category);
        Assert.Equal(0, _goldPouch.Condition.CurrentValue);
        Assert.Equal(0, _goldPouch.Quality.CurrentValue);
    }

    [Fact]
    public void AlterConditionAndQuality_DoNothing()
    {
        _goldPouch.AlterCondition(10, new EventBag());
        _goldPouch.AlterQuality(10, new EventBag());

        Assert.Equal(0, _goldPouch.Condition.CurrentValue);
        Assert.Equal(0, _goldPouch.Quality.CurrentValue);
        Assert.Equal(42, _goldPouch.Value);
    }

    [Fact]
    public void UnsupportedItemMembers_ThrowNotImplementedException()
    {
        Assert.Throws<NotImplementedException>(() => _goldPouch.Rarity);
        Assert.Throws<NotImplementedException>(() => _goldPouch.Enchantment);
        Assert.Throws<NotImplementedException>(() => _goldPouch.Mutators);
        Assert.Throws<NotImplementedException>(() => _goldPouch.SetEnchantment(new TestItemEnchantment(ItemRarity.Rare)));
        Assert.Throws<NotImplementedException>(() => _goldPouch.SetRarity(ItemRarity.Rare));
        Assert.Throws<NotImplementedException>(() => _goldPouch.AddMutator(new ValueMutator(1)));
        Assert.Throws<NotImplementedException>(() => _goldPouch.RemoveMutator(new ValueMutator(1)));
        Assert.Throws<NotImplementedException>(() => _goldPouch.AlterBaseValue(1));
    }
}
