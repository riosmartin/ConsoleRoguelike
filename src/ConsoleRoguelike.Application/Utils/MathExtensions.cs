namespace ConsoleRoguelike.Application.Utils;

public static class MathExtensions
{
    public static int Modulo(this int number, int count)
    {
        return (number % count + count) % count;
    }
}