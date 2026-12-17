using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class UseItemOnSelfAction : CharacterAction
{
    public UsableOnSelfItem Item { get; }

    public UseItemOnSelfAction(UsableOnSelfItem item)
    {
        Item = item ?? throw new ArgumentNullException(nameof(item));
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Item.Use((Humanoid)performer, world, eventBag);
        Item.AfterUsed((Humanoid)performer, world, eventBag);
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (performer is not Humanoid humanoid)
            return new InvalidPerformerResult(performer);

        if (!humanoid.HasItem((Item)Item))
            return new ItemNotFoundResult((Item)Item);

        return Item.ValidateUse(humanoid, world);
    }

    public bool ConsumesTurn => Item.ConsumesTurn;

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int>(Item.UseCost);
    }
}