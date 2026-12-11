using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Shared.Tests;

public class PointExtensionsTests
{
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
