namespace ConsoleRoguelike.GameRules.Engine.Time;

/// <summary>
/// How fast continuous time passes, from 1, the fastest, to 3. The rules only keep it: how long a tick is at each speed is up to
/// who has the clock.
/// </summary>
public static class GameSpeed
{
    public const int Fastest = 1;
    public const int Slowest = 3;

    public static bool IsValid(int speed)
    {
        return speed is >= Fastest and <= Slowest;
    }
}
