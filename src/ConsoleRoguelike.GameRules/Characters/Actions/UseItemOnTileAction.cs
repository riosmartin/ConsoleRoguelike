using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class UseItemOnTileAction : CharacterAction
{
    public UsableOnTileItem Item { get; }
    public Point TargetTile { get; }

    /// <summary>
    /// Who the performer aimed at, null for nobody. The action is invalid if a player's target isn't there any more (<see cref="World.IsIntendedTarget"/>).
    /// </summary>
    public TileInhabitant IntendedTarget { get; }

    public UseItemOnTileAction(UsableOnTileItem item, Point targetTile, TileInhabitant intendedTarget = null)
    {
        Item = item ?? throw new ArgumentNullException(nameof(item));
        TargetTile = targetTile;
        IntendedTarget = intendedTarget;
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

        if (!humanoid.HasItem((Item)Item))
            return new ItemNotFoundResult((Item)Item);

        if (!world.CanSee(performer, TargetTile))
            return new OutOfLineOfSightResult();

        ActionResult result = Item.ValidateUse(humanoid, TargetTile, world);
        if (result is not SuccessfulActionResult)
            return result;

        if (!world.IsIntendedTarget(performer, TargetTile, IntendedTarget))
            return new InvalidTargetResult();

        return result;
    }

    public bool ConsumesTurn => Item.ConsumesTurn;

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int>(Item.UseCost);
    }
}