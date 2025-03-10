namespace ConsoleRoguelike.Application.Utils;

public static class IEnumerableExtensions
{
    private static readonly Random _random = new Random();
    public static T Random<T>(this IEnumerable<T> enumerable)
    {
        return enumerable.OrderBy(s => _random.NextDouble()).First();
    }
}