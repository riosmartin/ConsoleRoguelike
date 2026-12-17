using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.Shared.Logging;

namespace ConsoleRoguelike.GameRules.Tests.Worlds;

/// <summary>
/// Inhabitants that expire by rounds: at the end of their round in the current map, or on arriving to theirs.
/// </summary>
public class ExpiringInhabitantsTests
{
    private readonly TestPlayer _player = new TestPlayer();
    private readonly EventBag _eventBag = new EventBag();

    private World CreateWorld(TestExpiringInhabitant inhabitant)
    {
        return new TestWorldBuilder().WithHero(_player, new Point(5, 5)).WithInhabitant(inhabitant, new Point(6, 5)).Build();
    }

    private void PlayRounds(World world, GameEngine engine, int rounds)
    {
        for (int i = 0; i < rounds; i++)
        {
            _player.SetNextAction(new PassAction());
            if (world.TimeMode is TimeMode.Continuous)
                engine.Tick(_eventBag);
            else
                engine.Next(_eventBag);
        }
    }

    [Theory]
    [InlineData(TimeMode.TurnBased)]
    [InlineData(TimeMode.Continuous)]
    public void Expires_WhenItsRoundComes_AndNotBefore(TimeMode mode)
    {
        TestExpiringInhabitant inhabitant = new TestExpiringInhabitant(300);
        World world = CreateWorld(inhabitant);
        world.SetTimeMode(mode);
        GameEngine engine = new GameEngine(world, new NullLogger());

        PlayRounds(world, engine, 299);

        Assert.Equal(299, world.CurrentRound);
        Assert.True(world.CurrentMap.InhabitantExists(inhabitant));

        PlayRounds(world, engine, 1);

        Assert.False(world.CurrentMap.InhabitantExists(inhabitant));
        Assert.Same(inhabitant, Assert.Single(_eventBag.Events.OfType<InhabitantExpiredEvent>()).Inhabitant);
    }

    [Fact]
    public void RemoveExpiredInhabitants_LeavesTheOtherMapsAlone()
    {
        World world = CreateWorld(new TestExpiringInhabitant(300));
        TileMap otherMap = new TileMap(new Tile[8, 8]);
        TestExpiringInhabitant away = new TestExpiringInhabitant(0);
        otherMap.AddInhabitant(away, new Point(2, 2));

        world.RemoveExpiredInhabitants(_eventBag);

        Assert.True(otherMap.InhabitantExists(away));
        Assert.Empty(_eventBag.Events);
    }

    [Fact]
    public void ChangeMap_RemovesWhatExpiredThere_BeforePlacingTheParty()
    {
        World world = CreateWorld(new TestExpiringInhabitant(300));
        TileMap destination = new TileMap(new Tile[8, 8]);
        TestExpiringInhabitant expired = new TestExpiringInhabitant(0);
        TestExpiringInhabitant lasting = new TestExpiringInhabitant(5);
        destination.AddInhabitant(expired, new Point(2, 2));
        destination.AddInhabitant(lasting, new Point(6, 6));

        Point position = world.ChangeMap(destination, new Point(2, 2), _player);

        Assert.Equal(new Point(2, 2), position);
        Assert.False(destination.InhabitantExists(expired));
        Assert.True(destination.InhabitantExists(lasting));
    }
}
