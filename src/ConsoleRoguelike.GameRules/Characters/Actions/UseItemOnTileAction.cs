using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class UseItemOnTileAction : CharacterAction
{
    public UsableOnTileItem Item { get; }
    public Point TargetTile { get; }

    public UseItemOnTileAction(UsableOnTileItem item, Point targetTile)
    {
        Item = item ?? throw new ArgumentNullException(nameof(item));
        TargetTile = targetTile;
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Item.Use((Humanoid)performer, TargetTile, world, eventBag);
        Item.AfterUsed((Humanoid)performer, TargetTile, world, eventBag);
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (performer is not Humanoid humanoid)
            return new InvalidPerformerResult(performer);

        if (!world.CanSee(performer, TargetTile))
            return new OutOfLineOfSightResult();

        return Item.ValidateUse(humanoid, TargetTile, world);
    }

    public bool ConsumesTurn => Item.ConsumesTurn;

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int>(Item.UseCost);
    }
}