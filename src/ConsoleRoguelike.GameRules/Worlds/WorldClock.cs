namespace ConsoleRoguelike.GameRules.Worlds;

public static class WorldClock
{
    public const int RoundsPerMinute = 5;
    public const int RoundsPerHour = 60 * RoundsPerMinute;
    public const int MinutesPerDay = 24 * 60;
    public const int OpeningMinute = 6 * 60;
    public const int WarningMinute = 19 * 60;
    public const int ClosingMinute = 20 * 60;
    public const int StartingMinute = 8 * 60;
    public static IReadOnlyList<int> DailyBoundaries { get; } = Array.AsReadOnly(new[] { OpeningMinute, WarningMinute, ClosingMinute });

    public static long ElapsedMinutes(int round) => StartingMinute + (long)round / RoundsPerMinute;
    public static int MinuteOfDay(int round) => (int)(ElapsedMinutes(round) % MinutesPerDay);
    public static long Day(int round) => ElapsedMinutes(round) / MinutesPerDay + 1;
    public static bool IsDaylight(int round) => MinuteOfDay(round) is >= OpeningMinute and < ClosingMinute;

    public static long NextBoundaryRound(int round, IReadOnlyList<int> boundaries)
    {
        int minute = MinuteOfDay(round);
        int next = minute < OpeningMinute ? OpeningMinute
                 : minute < ClosingMinute ? ClosingMinute
                 : MinutesPerDay + OpeningMinute;
        foreach (int boundary in boundaries)
        {
            int candidate = boundary > minute ? boundary : boundary + MinutesPerDay;
            next = Math.Min(next, candidate);
        }
        return (long)round - round % RoundsPerMinute + (next - minute) * RoundsPerMinute;
    }

    public static string Format(int round)
    {
        int minute = MinuteOfDay(round);
        return FormattableString.Invariant($"{minute / 60:00}:{minute % 60:00}");
    }
}
