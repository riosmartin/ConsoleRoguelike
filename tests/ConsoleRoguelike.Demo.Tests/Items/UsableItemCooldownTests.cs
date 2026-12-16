namespace ConsoleRoguelike.Demo.Tests.Items;

/// <summary>
/// Covers the cooldown handling shared by <see cref="BaseUsableOnSelfItem"/> and <see cref="BaseUsableOnTileItem"/>.
/// </summary>
public class UsableItemCooldownTests
{
    private readonly EventBag _eventBag = new EventBag();

    [Fact]
    public void UsableOnSelfItem_Constructor_AssignsCooldownsWithoutCosts()
    {
        TestUsableOnSelfItem item = new TestUsableOnSelfItem(cooldown: 3, remainingCooldown: 1);

        Assert.Empty(item.UseCost);
        Assert.True(item.ConsumesTurn);
        Assert.Equal(3, item.Cooldown);
        Assert.Equal(1, item.RemainingCooldown);
    }

    [Fact]
    public void UsableOnSelfItem_IncurCooldown_SetsTheFullCooldown()
    {
        TestUsableOnSelfItem item = new TestUsableOnSelfItem(cooldown: 3, remainingCooldown: 0);

        item.IncurCooldown(_eventBag);

        Assert.Equal(3, item.RemainingCooldown);
    }

    [Fact]
    public void UsableOnSelfItem_ReduceCooldown_CountsDownToZero()
    {
        TestUsableOnSelfItem item = new TestUsableOnSelfItem(cooldown: 2, remainingCooldown: 2);

        item.ReduceCooldown(_eventBag);
        Assert.Equal(1, item.RemainingCooldown);
        item.ReduceCooldown(_eventBag);
        Assert.Equal(0, item.RemainingCooldown);
        item.ReduceCooldown(_eventBag);
        Assert.Equal(0, item.RemainingCooldown);
    }

    [Fact]
    public void UsableOnTileItem_Constructor_AssignsRangeAndCooldownsWithoutCosts()
    {
        TestUsableOnTileItem item = new TestUsableOnTileItem(range: 5, cooldown: 3, remainingCooldown: 2);

        Assert.Empty(item.UseCost);
        Assert.True(item.ConsumesTurn);
        Assert.Equal(5, item.Range);
        Assert.Equal(3, item.Cooldown);
        Assert.Equal(2, item.RemainingCooldown);
    }

    [Fact]
    public void UsableOnTileItem_IncurAndReduceCooldown_CountDownToZero()
    {
        TestUsableOnTileItem item = new TestUsableOnTileItem(range: 5, cooldown: 2, remainingCooldown: 0);

        item.IncurCooldown(_eventBag);
        Assert.Equal(2, item.RemainingCooldown);
        item.ReduceCooldown(_eventBag);
        item.ReduceCooldown(_eventBag);
        item.ReduceCooldown(_eventBag);
        Assert.Equal(0, item.RemainingCooldown);
    }
}
