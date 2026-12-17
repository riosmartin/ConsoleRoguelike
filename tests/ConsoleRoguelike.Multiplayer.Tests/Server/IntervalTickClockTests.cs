using ConsoleRoguelike.Multiplayer.Server;

namespace ConsoleRoguelike.Multiplayer.Tests.Server;

public class IntervalTickClockTests
{
    [Fact]
    public async Task Started_TicksEveryInterval_UntilStopped()
    {
        using IntervalTickClock clock = new IntervalTickClock(TimeSpan.FromMilliseconds(20));
        using SemaphoreSlim ticks = new SemaphoreSlim(0);
        clock.Ticked += () => ticks.Release();

        Assert.False(await ticks.WaitAsync(TimeSpan.FromMilliseconds(60)));

        clock.Start();
        Assert.True(await ticks.WaitAsync(GameTestHost.Timeout));
        Assert.True(await ticks.WaitAsync(GameTestHost.Timeout));

        clock.Stop();
        //One can already be on its way.
        await ticks.WaitAsync(TimeSpan.FromMilliseconds(60));
        Assert.False(await ticks.WaitAsync(TimeSpan.FromMilliseconds(100)));
    }

    [Fact]
    public void DefaultInterval_IsHalfASecond()
    {
        Assert.Equal(TimeSpan.FromMilliseconds(500), new GameServerSettings("build").TickInterval);
    }
}
