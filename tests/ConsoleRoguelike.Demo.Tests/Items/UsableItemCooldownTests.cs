namespace ConsoleRoguelike.Demo.Tests.Items;

/// <summary>
/// Covers the cooldown handling shared by <see cref="BaseUsableOnSelfItem"/> and <see cref="BaseUsableOnTileItem"/>.
/// </summary>
public class UsableItemCooldownTests
{
    private readonly EventBag _eventBag = new EventBag();

    [Fact]
    public void UsableOnSelfItem_Constructor_AssignsCostAndCooldowns()
    {
        TestUsableOnSelfItem item = new TestUsableOnSelfItem(spCost: 7, cooldown: 3, remainingCooldown: 1);

        Assert.Equal(new Dictionary<CharacterResource, int> { { CharacterResource.Sp, 7 } }, item.UseCost);
        Assert.Equal(3, item.Cooldown);
        Assert.Equal(1, item.RemainingCooldown);
    }

    [Fact]
    public void UsableOnSelfItem_IncurCooldown_SetsTheFullCooldown()
    {
        TestUsableOnSelfItem item = new TestUsableOnSelfItem(spCost: 7, cooldown: 3, remainingCooldown: 0);

        item.IncurCooldown(_eventBag);

        Assert.Equal(3, item.RemainingCooldown);
    }

    [Fact]
    public void UsableOnSelfItem_ReduceCooldown_CountsDownToZero()
    {
        TestUsableOnSelfItem item = new TestUsableOnSelfItem(spCost: 7, cooldown: 2, remainingCooldown: 2);

        item.ReduceCooldown(_eventBag);
        Assert.Equal(1, item.RemainingCooldown);
        item.ReduceCooldown(_eventBag);
        Assert.Equal(0, item.RemainingCooldown);
        item.ReduceCooldown(_eventBag);
        Assert.Equal(0, item.RemainingCooldown);
    }

    [Fact]
    public void UsableOnTileItem_Constructor_AssignsCostRangeAndCooldowns()
    {
        TestUsableOnTileItem item = new TestUsableOnTileItem(spCost: 4, range: 5, cooldown: 3, remainingCooldown: 2);

        Assert.Equal(new Dictionary<CharacterResource, int> { { CharacterResource.Sp, 4 } }, item.UseCost);
        Assert.Equal(5, item.Range);
        Assert.Equal(3, item.Cooldown);
        Assert.Equal(2, item.RemainingCooldown);
    }

    [Fact]
    public void UsableOnTileItem_IncurAndReduceCooldown_CountDownToZero()
    {
        TestUsableOnTileItem item = new TestUsableOnTileItem(spCost: 4, range: 5, cooldown: 2, remainingCooldown: 0);

        item.IncurCooldown(_eventBag);
        Assert.Equal(2, item.RemainingCooldown);
        item.ReduceCooldown(_eventBag);
        item.ReduceCooldown(_eventBag);
        item.ReduceCooldown(_eventBag);
        Assert.Equal(0, item.RemainingCooldown);
    }
}
