using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.Demo.Characters;

namespace ConsoleRoguelike.Application.Tests.Sessions;

public class GameSessionExtensionsTests
{
    private readonly Hero _bo = new Hero(Guid.NewGuid(), "Bo", 100);
    private readonly TestGameSession _session;

    public GameSessionExtensionsTests()
    {
        _session = new TestGameSession(new TestWorldBuilder().WithPlayer(_bo, new Point(7, 5)).Build());
    }

    [Theory]
    [InlineData(false, false, false, false)]
    [InlineData(false, false, true, false)]
    [InlineData(true, false, false, false)]
    [InlineData(true, false, true, true)]
    [InlineData(false, true, true, false)]
    [InlineData(true, true, true, false)]
    public void IsWaitingForLivingPlayers_OnlyWhenEveryLivingPlayerIsAway(bool heroDead, bool boDead, bool boAway, bool expected)
    {
        if (heroDead)
            _session.Hero.Die(_session.World, new EventBag());
        if (boDead)
            _bo.Die(_session.World, new EventBag());
        if (boAway)
            _session.AwayPlayers.Add(_bo);

        Assert.Equal(expected, _session.IsWaitingForLivingPlayers());
    }
}
