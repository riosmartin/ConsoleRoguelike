using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.Shared.Logging;

namespace ConsoleRoguelike.GameRules.Tests.Engine.Time;

/// <summary>
/// What <see cref="TurnBasedTime"/> answers. The turns it plays are covered in <see cref="GameEngineTests"/>.
/// </summary>
public class TurnBasedTimeTests
{
    private readonly TurnBasedTime _time = new TurnBasedTime();
    private readonly TurnProcessor _processor = new TurnProcessor(new NullLogger());
    private readonly EventBag _eventBag = new EventBag();
    private readonly TestPlayer _hero = new TestPlayer("Hero");
    private readonly TestPlayer _ally = new TestPlayer("Ally");

    private World CreateWorld()
    {
        return new TestWorldBuilder().WithHero(_hero, new Point(1, 1)).WithPlayer(_ally, new Point(3, 3)).Build();
    }

    [Fact]
    public void Mode_IsTurnBased_AndActionsWaitForTheirAnswer()
    {
        Assert.Equal(TimeMode.TurnBased, _time.Mode);
        Assert.False(_time.ReplacesActions);
    }

    [Fact]
    public void BeforeTheTurnStarts_NobodyIsAwaitedNorCanAct()
    {
        World world = CreateWorld();

        Assert.Null(_time.GetAwaitedPlayer(world));
        Assert.False(_time.CanAct(world, _hero));
    }

    [Fact]
    public void OnAPlayersTurn_OnlyThatPlayerIsAwaitedAndCanAct()
    {
        World world = CreateWorld();
        _time.Next(world, _processor, _eventBag);

        Assert.Same(_hero, _time.GetAwaitedPlayer(world));
        Assert.True(_time.CanAct(world, _hero));
        Assert.False(_time.CanAct(world, _ally));
    }

    [Fact]
    public void AfterPassing_UntilTheTurnEnds_NobodyIsAwaited()
    {
        World world = CreateWorld();
        _time.Next(world, _processor, _eventBag);

        _hero.Pass(world, _eventBag);

        Assert.Null(_time.GetAwaitedPlayer(world));
        Assert.False(_time.CanAct(world, _hero));
    }

    [Fact]
    public void OnAnNpcsTurn_NobodyIsAwaited()
    {
        TestCreature creature = new TestCreature();
        World world = new TestWorldBuilder().WithInhabitant(creature, new Point(5, 5)).WithHero(_hero, new Point(1, 1)).Build();

        creature.StartTurn(world, _eventBag);

        Assert.Null(_time.GetAwaitedPlayer(world));
        Assert.False(_time.CanAct(world, _hero));
    }

    [Fact]
    public void OnceEveryPlayerIsDead_WithNobodyLeftInTheQueue_NobodyIsAwaited()
    {
        World world = CreateWorld();
        _hero.Die(world, _eventBag);
        _ally.Die(world, _eventBag);

        Assert.Null(_time.GetAwaitedPlayer(world));
        Assert.False(_time.CanAct(world, _hero));
        Assert.False(_time.Next(world, _processor, _eventBag));
    }

    [Fact]
    public void Next_TellsWhetherAnythingWasPlayed()
    {
        World world = CreateWorld();

        Assert.True(_time.Next(world, _processor, _eventBag));
        Assert.False(_time.Next(world, _processor, _eventBag));

        _hero.SetNextAction(new PassAction());
        Assert.True(_time.Next(world, _processor, _eventBag));
        Assert.False(_time.Next(world, _processor, _eventBag));
    }

    [Fact]
    public void Next_AnInvalidActionOfThePlayer_CountsAsPlayed()
    {
        World world = CreateWorld();
        _time.Next(world, _processor, _eventBag);
        _hero.SetNextAction(new WalkAction(new Point(5, 0)));

        Assert.True(_time.Next(world, _processor, _eventBag));
        Assert.True(_time.CanAct(world, _hero));
    }

    [Fact]
    public void Next_AfterTravelling_PlaysTheRestOfTheTravellersTurn()
    {
        World world = CreateWorld();
        _time.Next(world, _processor, _eventBag);
        TileMap destination = new TestWorldBuilder().Build().CurrentMap;
        world.ChangeMap(destination, new Point(2, 2), _hero);
        _hero.Pass(world, _eventBag);

        Assert.True(_time.Next(world, _processor, _eventBag));
        Assert.Same(_ally, _time.GetAwaitedPlayer(world));
    }

    [Fact]
    public void Tick_DoesNothing()
    {
        World world = CreateWorld();
        _time.Next(world, _processor, _eventBag);
        PassAction action = new PassAction();
        _hero.SetNextAction(action);
        EventBag eventBag = new EventBag();

        Assert.False(_time.Tick(world, _processor, eventBag));
        Assert.False(new GameEngine(world).Tick(eventBag));

        Assert.Empty(eventBag.Events);
        Assert.Same(_hero, world.CurrentCharacter());
        Assert.Same(action, _hero.GetAction(world));
    }
}
