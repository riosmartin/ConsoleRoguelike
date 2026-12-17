using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class UseItemOnItemAction : CharacterAction
{
    public UsableOnItemItem Item { get; }
    public Item TargetItem { get; }

    public UseItemOnItemAction(UsableOnItemItem item, Item targetItem)
    {
        Item = item ?? throw new ArgumentNullException(nameof(item));
        TargetItem = targetItem;
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Item.Use((Humanoid)performer, TargetItem, world, eventBag);
        Item.AfterUsed((Humanoid)performer, TargetItem, world, eventBag);
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (performer is not Humanoid humanoid)
            return new InvalidPerformerResult(performer);

        if (!humanoid.HasItem((Item)Item))
            return new ItemNotFoundResult((Item)Item);

        if (!humanoid.HasItem(TargetItem))
            return new ItemNotFoundResult(TargetItem);

        return Item.ValidateUse(humanoid, TargetItem, world);
    }

    public bool ConsumesTurn => Item.ConsumesTurn;

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int> (Item.UseCost);
    }
}