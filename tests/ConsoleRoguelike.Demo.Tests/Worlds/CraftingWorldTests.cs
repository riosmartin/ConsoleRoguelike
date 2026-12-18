using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.Demo.Tests.Worlds;

/// <summary>
/// What crafting needs from a generated world: stations that can be reached, and what is found on the floor.
/// </summary>
public class CraftingWorldTests
{
    private readonly World _world = new WorldGenerator().Generate();

    private HashSet<Point> GetReachableTiles()
    {
        TileMap map = _world.CurrentMap;
        Point start = map.GetInhabitantPosition(_world.Players[0]);
        HashSet<Point> reached = new HashSet<Point> { start };
        Queue<Point> pending = new Queue<Point>(reached);

        while (pending.Any())
        {
            Point position = pending.Dequeue();
            foreach (Point neighbor in ConsoleRoguelike.Shared.PointExtensions.OrthogonalDirections.Select(x => position + x))
            {
                if (map.IsWalkable(neighbor) && map.GetInhabitantAt(neighbor) is not BaseTrader && reached.Add(neighbor))
                    pending.Enqueue(neighbor);
            }
        }

        return reached;
    }

    private static bool IsInReach(TileMap map, Point position, CraftingSource source)
    {
        return ConsoleRoguelike.Shared.PointExtensions.NeighborDirections.Select(x => position + x).Any(x => !map.IsOutOfBounds(x) && map.GetTile(x).Provides(source));
    }

    [Theory]
    [InlineData(CraftingSource.Fire)]
    [InlineData(CraftingSource.Water)]
    [InlineData(CraftingSource.Anvil)]
    public void Lindernix_HasEveryStationWithinReach(CraftingSource source)
    {
        Assert.Contains(GetReachableTiles(), x => IsInReach(_world.CurrentMap, x, source));
    }

    [Fact]
    public void TheInn_HasFireAndWaterInReachOfTheSameTiles()
    {
        IEnumerable<Point> both = GetReachableTiles().Where(x => IsInReach(_world.CurrentMap, x, CraftingSource.Fire) && IsInReach(_world.CurrentMap, x, CraftingSource.Water));

        Assert.Equal(new[] { new Point(97, 39), new Point(98, 39) }, both.OrderBy(x => x.X));
    }

    [Fact]
    public void ForestsAndCaverns_HaveGatheringNodesInsteadOfLooseResources()
    {
        WorldState state = _world.CaptureState();
        int forests = 0;
        int caverns = 0;

        foreach (MapState map in state.Maps)
        {
            List<string> items = map.ItemPiles.SelectMany(x => x.Items).Select(id => state.Entities.Single(x => x.Id == id).Type.Split('.').Last()).ToList();
            if (map.Tiles.Contains((byte)Tile.ForestFloor))
            {
                forests++;
                Assert.DoesNotContain(nameof(WoodLog), items);
                Assert.Contains(map.Inhabitants, x => state.Entities.Single(e => e.Id == x.Id).Type.EndsWith(".Tree"));
            }
            else if (map.Tiles.Contains((byte)Tile.CavernFloor))
            {
                caverns++;
                Assert.Equal(1, items.Count(x => x.EndsWith("RecipeItem")));
                Assert.DoesNotContain(items, x => x.EndsWith("Ingot"));
                Assert.InRange(map.Inhabitants.Count(x => state.Entities.Single(e => e.Id == x.Id).Type.EndsWith("Vein")), 8, 16);
            }
        }

        Assert.Equal((8, 8), (forests, caverns));
    }
}
