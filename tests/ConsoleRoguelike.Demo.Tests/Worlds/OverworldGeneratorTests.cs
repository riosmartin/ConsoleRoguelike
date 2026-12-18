using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Gathering;

namespace ConsoleRoguelike.Demo.Tests.Worlds;

public class OverworldGeneratorTests
{
    private readonly TileMap _center = new TileMap(new Tile[OverworldGenerator.MapWidth, OverworldGenerator.MapHeight]);

    //The maps by their position in the grid, following their borders from the center.
    private Dictionary<Point, TileMap> Generate(int seed)
    {
        new OverworldGenerator(new Random(seed)).Surround(_center);
        Dictionary<Point, TileMap> grid = new Dictionary<Point, TileMap> { { new Point(0, 0), _center } };
        Queue<Point> pending = new Queue<Point>(grid.Keys);
        while (pending.Any())
        {
            Point cell = pending.Dequeue();
            foreach ((MapBorder border, TileMap map) in grid[cell].BorderingMaps)
            {
                Point neighbor = cell + border.GetDirection();
                Assert.Same(grid[cell], map.BorderingMaps[border.GetOpposite()]);
                if (grid.TryAdd(neighbor, map))
                    pending.Enqueue(neighbor);
                else
                    Assert.Same(grid[neighbor], map);
            }
        }
        return grid;
    }

    [Fact]
    public void Constructor_And_Surround_InvalidArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new OverworldGenerator(null));
        Assert.Throws<ArgumentException>(() => new OverworldGenerator(new Random(1)).Surround(new TileMap(new Tile[128, 63])));
    }

    [Fact]
    public void Surround_ExposesTheForestsAndTheirCavernsWithForestResourceNodes()
    {
        OverworldGenerator generator = new OverworldGenerator(new Random(1));

        generator.Surround(_center);

        Assert.Equal(8, generator.Forests.Distinct().Count());
        Assert.True(generator.Forests.Select(x => x.Transitions.Values.Single().DestinationMap).SequenceEqual(generator.Caverns));
        Assert.All(generator.Forests.SelectMany(x => x.Inhabitants.Values), x => Assert.IsAssignableFrom<ResourceNode>(x.Object));
        Assert.All(generator.Caverns, x => Assert.Empty(x.Inhabitants));
    }

    [Fact]
    public void Surround_CreatesAThreeByThreeGridOfDifferentMaps()
    {
        Dictionary<Point, TileMap> grid = Generate(1);

        Assert.Equal(9, grid.Count);
        Assert.Equal(9, grid.Values.Distinct().Count());
        Assert.All(grid.Keys, x => Assert.True(Math.Abs(x.X) <= 1 && Math.Abs(x.Y) <= 1));
        Assert.Equal(9, grid.Values.Select(MapAnalysis.Draw).Distinct().Count());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void Surround_ConnectedBordersCanBeCrossedAnywhereAndTheOutsideIsClosed(int seed)
    {
        foreach ((Point cell, TileMap map) in Generate(seed).Where(x => x.Value != _center))
        {
            Assert.Single(MapAnalysis.Regions(map, x => x.IsWalkable()));
            foreach (MapBorder border in Enum.GetValues<MapBorder>())
            {
                List<Point> positions = MapAnalysis.Positions(map).Where(x => map.IsOutOfBounds(x + border.GetDirection())).ToList();
                int crossings = positions.Count(x => map.GetBorderTransition(x, border) is not null);

                if (map.BorderingMaps.ContainsKey(border))
                    Assert.Equal(positions.Count - 2, crossings);
                else
                    Assert.True(crossings == 0 && positions.Skip(1).SkipLast(1).All(x => !map.IsWalkable(x)));
            }
        }
    }

    [Fact]
    public void Surround_EachForestLeadsToItsOwnCavern()
    {
        List<TileMap> forests = Generate(1).Values.Where(x => x != _center).ToList();

        List<TileMap> caverns = forests.Select(x => Assert.Single(x.Transitions).Value.DestinationMap).ToList();

        Assert.Empty(_center.Transitions);
        Assert.Equal(8, caverns.Distinct().Count());
        Assert.All(forests, x => Assert.Equal(Tile.CavernEntrance, x.GetTile(x.Transitions.Keys.Single())));
        Assert.All(forests.Zip(caverns), x => Assert.Same(x.First, Assert.Single(x.Second.Transitions).Value.DestinationMap));
        Assert.All(caverns, x => Assert.Empty(x.BorderingMaps));
        Assert.All(forests, x => Assert.True(x.Transitions.Keys.All(y => y.X >= 8 && y.Y >= 8 && y.X < 120 && y.Y < 56)));
    }
}
