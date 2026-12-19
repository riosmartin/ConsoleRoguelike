using ConsoleRoguelike.Demo.Inhabitants.Camping;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Items.Instances;

public class Tent : BaseUsableOnTileItem
{
    public Tent(Guid id, ItemCondition condition, ItemQuality quality)
        : base(id, ItemCategory.Tool, condition, quality, 18f, 100, 1, 0, 0) { }

    public override ActionResult ValidateUse(Humanoid user, Point targetTile, World world)
    {
        TileMap map = world.CurrentMap;
        if (!map.HasDaylight || !map.IsWilderness || !PointExtensions.NeighborDirections.Contains(targetTile - map.GetInhabitantPosition(user)))
            return new InvalidTargetResult();
        foreach (Point point in new Rectangle(targetTile.X - 1, targetTile.Y - 1, 3, 3).Positions())
        {
            if (map.IsOutOfBounds(point) || !map.IsWalkable(point) || map.GetTile(point) is Tile.VoidFloor or Tile.Door or Tile.WoodenDoor ||
                (map.IsOccupied(point) && map.GetInhabitantAt(point) != user) || point == map.GetInhabitantPosition(user) && point == targetTile ||
                map.GetTransitionAt(point) is not null || map.IsNextToExit(point) || map.Premises.Any(x => x.Contains(point)))
                return new InvalidTargetResult();
            if (map.Inhabitants.Values.Any(x => x.Object is DeployedTent && Math.Abs(x.Position.X - point.X) <= 1 && Math.Abs(x.Position.Y - point.Y) <= 1))
                return new InvalidTargetResult();
        }
        return new SuccessfulActionResult();
    }

    public override void Use(Humanoid user, Point targetTile, World world, EventBag eventBag)
        => world.CurrentMap.AddInhabitant(new DeployedTent(Guid.NewGuid(), this), targetTile);

    public override void AfterUsed(Humanoid user, Point targetTile, World world, EventBag eventBag) => user.RemoveItem(this);
}