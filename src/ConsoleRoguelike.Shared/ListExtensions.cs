namespace ConsoleRoguelike.Shared;

public class ListExtensions
{
    private static readonly Random _rng = new Random();

    public static T Random<T>(List<T> list)
    {
        if (list == null || list.Count == 0)
            throw new ArgumentException("List is null or empty");

        int index = _rng.Next(list.Count);
        return list[index];
    }
}