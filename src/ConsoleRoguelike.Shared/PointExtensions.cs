using SadRogue.Primitives;

namespace ConsoleRoguelike.Shared;

public static class PointExtensions
{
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