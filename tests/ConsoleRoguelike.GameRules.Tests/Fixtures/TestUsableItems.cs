namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

/// <summary>
/// Usable items that record how they were called and return a configurable validation result.
/// </summary>
public class TestUsableOnSelfItem : BaseItem, UsableOnSelfItem
{
    public Dictionary<CharacterResource, int> UseCost { get; } = new Dictionary<CharacterResource, int> { { CharacterResource.Food, 15 } };
    public bool ConsumesTurn { get; set; } = true;
    public int Cooldown => 0;
    public int RemainingCooldown => 0;
    public ActionResult ValidationResult { get; set; } = new SuccessfulActionResult();
    public List<string> Calls { get; } = new List<string>();

    public TestUsableOnSelfItem() : base(Guid.NewGuid(), ItemCategory.ConsumablePotion, new ItemCondition(50), new ItemQuality(50), 0.2f, 10)
    {

    }

    public void Use(Humanoid user, World world, EventBag eventBag)
    {
        Calls.Add(nameof(Use));
    }

    public void AfterUsed(Humanoid user, World world, EventBag eventBag)
    {
        Calls.Add(nameof(AfterUsed));
    }

    public ActionResult ValidateUse(Humanoid user, World world)
    {
        return ValidationResult;
    }

    public void ReduceCooldown(EventBag eventBag)
    {

    }

    public void IncurCooldown(EventBag eventBag)
    {

    }
}

public class TestUsableOnTileItem : BaseItem, UsableOnTileItem
{
    public Dictionary<CharacterResource, int> UseCost { get; } = new Dictionary<CharacterResource, int> { { CharacterResource.Food, 20 } };
    public bool ConsumesTurn { get; set; } = true;
    public int Range => 3;
    public int Cooldown => 0;
    public int RemainingCooldown => 0;
    public ActionResult ValidationResult { get; set; } = new SuccessfulActionResult();
    public List<(string Call, Point Tile)> Calls { get; } = new List<(string, Point)>();

    public TestUsableOnTileItem() : base(Guid.NewGuid(), ItemCategory.Wand, new ItemCondition(50), new ItemQuality(50), 0.5f, 10)
    {

    }

    public void Use(Humanoid user, Point targetTile, World world, EventBag eventBag)
    {
        Calls.Add((nameof(Use), targetTile));
    }

    public void AfterUsed(Humanoid user, Point targetTile, World world, EventBag eventBag)
    {
        Calls.Add((nameof(AfterUsed), targetTile));
    }

    public ActionResult ValidateUse(Humanoid user, Point targetTile, World world)
    {
        return ValidationResult;
    }

    public void ReduceCooldown(EventBag eventBag)
    {

    }

    public void IncurCooldown(EventBag eventBag)
    {

    }
}

public class TestUsableOnItemItem : BaseItem, UsableOnItemItem
{
    public Dictionary<CharacterResource, int> UseCost { get; } = new Dictionary<CharacterResource, int> { { CharacterResource.Food, 25 } };
    public bool ConsumesTurn { get; set; } = true;
    public int Cooldown => 0;
    public int RemainingCooldown => 0;
    public ActionResult ValidationResult { get; set; } = new SuccessfulActionResult();
    public List<(string Call, Item Target)> Calls { get; } = new List<(string, Item)>();

    public TestUsableOnItemItem() : base(Guid.NewGuid(), ItemCategory.Tool, new ItemCondition(50), new ItemQuality(50), 0.5f, 10)
    {

    }

    public void Use(Humanoid user, Item targetItem, World world, EventBag eventBag)
    {
        Calls.Add((nameof(Use), targetItem));
    }

    public void AfterUsed(Humanoid user, Item targetItem, World world, EventBag eventBag)
    {
        Calls.Add((nameof(AfterUsed), targetItem));
    }

    public ActionResult ValidateUse(Humanoid user, Item targetItem, World world)
    {
        return ValidationResult;
    }

    public bool ValidateTargetItem(Item item)
    {
        return true;
    }

    public void ReduceCooldown(EventBag eventBag)
    {

    }

    public void IncurCooldown(EventBag eventBag)
    {

    }
}
