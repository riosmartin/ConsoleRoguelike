namespace ConsoleRoguelike.GameRules.Engine.Time;

public static class TimeSystems
{
    private static readonly Dictionary<TimeMode, TimeSystem> _timeSystems = new Dictionary<TimeMode, TimeSystem>
    {
        {TimeMode.TurnBased, new TurnBasedTime()},
        {TimeMode.Continuous, new ContinuousTime()},
    };

    public static TimeSystem Get(TimeMode mode)
    {
        return _timeSystems[mode];
    }
}
