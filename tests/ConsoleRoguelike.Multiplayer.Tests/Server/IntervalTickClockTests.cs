using ConsoleRoguelike.Multiplayer.Server;

namespace ConsoleRoguelike.Multiplayer.Tests.Server;

public class IntervalTickClockTests
{
    [Fact]
    public async Task Started_TicksEveryInterval_UntilStopped()
    {
        using IntervalTickClock clock = new IntervalTickClock();
        using SemaphoreSlim ticks = new SemaphoreSlim(0);
        clock.Ticked += () => ticks.Release();

        Assert.False(await ticks.WaitAsync(TimeSpan.FromMilliseconds(60)));

        clock.Start(TimeSpan.FromMilliseconds(20));
        Assert.True(await ticks.WaitAsync(GameTestHost.Timeout));
        Assert.True(await ticks.WaitAsync(GameTestHost.Timeout));

        clock.Stop();
        //One can already be on its way.
        await ticks.WaitAsync(TimeSpan.FromMilliseconds(60));
        Assert.False(await ticks.WaitAsync(TimeSpan.FromMilliseconds(100)));
    }

    [Fact]
    public void Start_AnIntervalUnderAMillisecond_Throws()
    {
        using IntervalTickClock clock = new IntervalTickClock();

        Assert.Throws<ArgumentOutOfRangeException>(() => clock.Start(TimeSpan.Zero));
    }

    [Fact]
    public void DefaultIntervals_AreATenthAQuarterAndHalfASecond_FromTheFastestSpeed()
    {
        Assert.Equal(new[] { TimeSpan.FromMilliseconds(100), TimeSpan.FromMilliseconds(250), TimeSpan.FromMilliseconds(500) }, new GameServerSettings("build").TickIntervals);
    }
}
