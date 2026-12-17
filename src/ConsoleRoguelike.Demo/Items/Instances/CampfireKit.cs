using ConsoleRoguelike.Demo.Events;
using ConsoleRoguelike.Demo.Inhabitants.Campfires;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Items.Instances;

/// <summary>
/// Lights a <see cref="Campfire"/> on one of the 8 tiles around, where it doesn't close a door or a way out.
/// </summary>
public class CampfireKit : BaseUsableOnTileItem
{
    public CampfireKit(Guid id,
                       ItemCondition condition,
                       ItemQuality quality) : base(id, ItemCategory.Tool, condition, quality, 1.5f, 15, 1, 0, 0)
    {

    }

    public override void Use(Humanoid user, Point targetTile, World world, EventBag eventBag)
    {
        Campfire campfire = new Campfire(Guid.NewGuid(), world.CurrentRound + Campfire.DurationRounds);
        world.CurrentMap.AddInhabitant(campfire, targetTile);
        eventBag.AddEvent(new CampfirePlacedEvent(user, campfire, targetTile));
    }

    public override ActionResult ValidateUse(Humanoid user, Point targetTile, World world)
    {
        TileMap map = world.CurrentMap;
        if (!PointExtensions.NeighborDirections.Contains(targetTile - map.GetInhabitantPosition(user)))
            return new OutOfRangeResult();

        if (!map.IsWalkable(targetTile)
            || map.IsOccupied(targetTile)
            || map.GetTile(targetTile) is Tile.Door or Tile.WoodenDoor
            || map.GetTransitionAt(targetTile) is not null
            || map.IsNextToExit(targetTile))
            return new InvalidTargetResult();

        return new SuccessfulActionResult();
    }

    public override void AfterUsed(Humanoid user, Point targetTile, World world, EventBag eventBag)
    {
        user.RemoveItem(this);
    }
}
