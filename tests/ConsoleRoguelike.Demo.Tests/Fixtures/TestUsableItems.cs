namespace ConsoleRoguelike.Demo.Tests.Fixtures;

/// <summary>
/// Usable-on-self item with a cooldown, to test the cooldown handling of <see cref="BaseUsableOnSelfItem"/>.
/// </summary>
public class TestUsableOnSelfItem : BaseUsableOnSelfItem
{
    public TestUsableOnSelfItem(int spCost, int cooldown, int remainingCooldown) : base(Guid.NewGuid(), ItemCategory.Misc, new ItemCondition(50), new ItemQuality(50), 1f, 10, spCost, cooldown, remainingCooldown)
    {

    }

    public override void Use(Humanoid user, World world, EventBag eventBag)
    {

    }

    public override ActionResult ValidateUse(Humanoid user, World world)
    {
        return new SuccessfulActionResult();
    }

    public override void AfterUsed(Humanoid user, World world, EventBag eventBag)
    {

    }
}

/// <summary>
/// Usable-on-tile item with a cooldown, to test the cooldown handling of <see cref="BaseUsableOnTileItem"/>.
/// </summary>
public class TestUsableOnTileItem : BaseUsableOnTileItem
{
    public TestUsableOnTileItem(int spCost, int range, int cooldown, int remainingCooldown) : base(Guid.NewGuid(), ItemCategory.Misc, new ItemCondition(50), new ItemQuality(50), 1f, 10, spCost, range, cooldown, remainingCooldown)
    {

    }

    public override void Use(Humanoid user, Point targetTile, World world, EventBag eventBag)
    {

    }

    public override ActionResult ValidateUse(Humanoid user, Point targetTile, World world)
    {
        return new SuccessfulActionResult();
    }

    public override void AfterUsed(Humanoid user, Point targetTile, World world, EventBag eventBag)
    {

    }
}
