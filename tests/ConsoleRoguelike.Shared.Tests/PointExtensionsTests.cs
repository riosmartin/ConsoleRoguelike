using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Shared.Tests;

public class PointExtensionsTests
{
    [Fact]
    public void OrthogonalDirections_AreTheFourAdjacentTiles()
    {
        Assert.Equal(new[] { new Point(0, -1), new Point(1, 0), new Point(0, 1), new Point(-1, 0) }, PointExtensions.OrthogonalDirections);
    }

    [Fact]
    public void NeighborDirections_AreTheEightSurroundingTilesInClockwiseOrder()
    {
        Point[] directions = PointExtensions.NeighborDirections;

        Assert.Equal(8, directions.Distinct().Count());
        Assert.All(directions, x => Assert.True(x != new Point(0, 0) && Math.Abs(x.X) <= 1 && Math.Abs(x.Y) <= 1));
        Assert.Equal(new Point(0, -1), directions[0]);
        Assert.Equal(new Point(1, -1), directions[1]);
        Assert.All(Enumerable.Range(0, 8), i => Assert.True(directions[i].IsAdjacent(directions[(i + 1) % 8])));
    }

    [Theory]
    [InlineData(1, 0)]
    [InlineData(-1, 0)]
    [InlineData(0, 1)]
    [InlineData(0, -1)]
    public void IsAdjacent_OrthogonalNeighbour_ReturnsTrue(int dx, int dy)
    {
        Point origin = new Point(5, 5);

        Assert.True(origin.IsAdjacent(origin + new Point(dx, dy)));
    }

    [Theory]
    [InlineData(1, 1)]
    [InlineData(-1, -1)]
    [InlineData(1, -1)]
    [InlineData(-1, 1)]
    public void IsAdjacent_DiagonalNeighbour_ReturnsFalse(int dx, int dy)
    {
        Point origin = new Point(5, 5);

        Assert.False(origin.IsAdjacent(origin + new Point(dx, dy)));
    }

    [Theory]
    [InlineData(0, 0)]
    [InlineData(2, 0)]
    [InlineData(0, -2)]
    [InlineData(2, -1)]
    [InlineData(-1, 2)]
    public void IsAdjacent_NonNeighbour_ReturnsFalse(int dx, int dy)
    {
        Point origin = new Point(5, 5);

        Assert.False(origin.IsAdjacent(origin + new Point(dx, dy)));
    }

    [Fact]
    public void IsAdjacent_IsSymmetric()
    {
        Point a = new Point(2, 3);
        Point b = new Point(2, 4);

        Assert.Equal(a.IsAdjacent(b), b.IsAdjacent(a));
    }

    [Theory]
    [InlineData(0, 0, 0, 0, 0)]
    [InlineData(0, 0, 3, 4, 5)]
    [InlineData(1, 1, 2, 2, 1.4142135623730951)]
    [InlineData(5, 5, 5, 1, 4)]
    [InlineData(-2, -2, 1, 2, 5)]
    public void Distance_ReturnsEuclideanDistance(int ax, int ay, int bx, int by, double expected)
    {
        Assert.Equal(expected, new Point(ax, ay).Distance(new Point(bx, by)), 10);
    }
}
