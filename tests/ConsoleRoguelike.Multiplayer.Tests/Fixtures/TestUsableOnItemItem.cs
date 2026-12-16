using ConsoleRoguelike.GameRules.Characters.Actions.Results;

namespace ConsoleRoguelike.Multiplayer.Tests.Fixtures;

/// <summary>
/// An item usable on another item. No Demo item is one yet, but <see cref="UseItemOnItemAction"/> refers to one.
/// </summary>
public class TestUsableOnItemItem : BaseItem, UsableOnItemItem
{
    public Dictionary<CharacterResource, int> UseCost => new Dictionary<CharacterResource, int>();
    public bool ConsumesTurn => true;
    public int Cooldown => 0;
    public int RemainingCooldown => 0;

    public TestUsableOnItemItem(Guid id, ItemCondition condition, ItemQuality quality) : base(id, ItemCategory.Misc, condition, quality, 1f, 10)
    {

    }

    public void Use(Humanoid user, Item targetItem, World world, EventBag eventBag)
    {

    }

    public ActionResult ValidateUse(Humanoid user, Item targetItem, World world)
    {
        return new SuccessfulActionResult();
    }

    public void AfterUsed(Humanoid user, Item targetItem, World world, EventBag eventBag)
    {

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
