using SadRogue.Primitives;

namespace ConsoleRoguelike.Shared;

public static class PointExtensions
{
    /// <summary>
    /// Up, right, down and left.
    /// </summary>
    public static readonly Point[] OrthogonalDirections = { new Point(0, -1), new Point(1, 0), new Point(0, 1), new Point(-1, 0) };

    /// <summary>
    /// The orthogonal and diagonal directions, in clockwise order starting from up, so consecutive ones are next to each other.
    /// </summary>
    public static readonly Point[] NeighborDirections =
    {
        new Point(0, -1), new Point(1, -1), new Point(1, 0), new Point(1, 1), new Point(0, 1), new Point(-1, 1), new Point(-1, 0), new Point(-1, -1)
    };

    public static bool IsAdjacent(this Point a, Point b)
    {
        Point delta = b - a;
        return Math.Abs(delta.X) + Math.Abs(delta.Y) == 1;
    }

    public static double Distance(this Point a, Point b)
    {
        Point delta = b - a;
        return Math.Sqrt(delta.X * delta.X + delta.Y * delta.Y);
    }
}