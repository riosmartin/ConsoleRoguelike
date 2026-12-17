using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.Shared.Logging;

namespace ConsoleRoguelike.GameRules.Tests.Engine.Time;

public class TurnProcessorTests
{
    private readonly RecordingLogger _logger = new RecordingLogger();
    private readonly TurnProcessor _processor;
    private readonly EventBag _eventBag = new EventBag();
    private readonly TestPlayer _hero = new TestPlayer("Hero");
    private readonly TestCreature _creature = new TestCreature();
    private readonly List<ActionResult> _invalidResults = new List<ActionResult>();
    private readonly World _world;

    public TurnProcessorTests()
    {
        _processor = new TurnProcessor(_logger);
        _processor.OnInvalidActionResult += (_, _, result) => _invalidResults.Add(result);
        _world = new TestWorldBuilder().WithHero(_hero, new Point(1, 1)).WithInhabitant(_creature, new Point(5, 5)).Build();
    }

    [Fact]
    public void Constructor_NullLogger_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new TurnProcessor(null));
    }

    [Fact]
    public void StartTurn_StartsItOnlyOnce()
    {
        Assert.True(_processor.StartTurn(_hero, _world, _eventBag));
        Assert.False(_processor.StartTurn(_hero, _world, _eventBag));
        Assert.Equal(TurnState.PlayingTurn, _hero.TurnState);
    }

    [Fact]
    public void ExecuteAction_AValidOne_IsPerformed()
    {
        _processor.StartTurn(_hero, _world, _eventBag);

        _processor.ExecuteAction(_hero, new WalkAction(new Point(1, 0)), _world, _eventBag);

        Assert.Equal(new Point(2, 1), _world.CurrentMap.GetInhabitantPosition(_hero));
        Assert.Equal(TurnState.EndingTurn, _hero.TurnState);
        Assert.Empty(_invalidResults);
    }

    [Fact]
    public void ExecuteAction_AnInvalidOneOfAPlayer_IsReportedAndKeepsTheTurn()
    {
        _processor.StartTurn(_hero, _world, _eventBag);

        _processor.ExecuteAction(_hero, new WalkAction(new Point(5, 0)), _world, _eventBag);

        Assert.IsType<OutOfRangeResult>(Assert.Single(_invalidResults));
        Assert.Equal(TurnState.PlayingTurn, _hero.TurnState);
        Assert.Empty(_logger.Entries);
    }

    [Fact]
    public void ExecuteAction_AnInvalidOneOfAnNpc_IsReportedLoggedAndLosesTheTurn()
    {
        _world.AdvanceTurn();
        _processor.StartTurn(_creature, _world, _eventBag);

        _processor.ExecuteAction(_creature, new WalkAction(new Point(5, 0)), _world, _eventBag);

        Assert.IsType<OutOfRangeResult>(Assert.Single(_invalidResults));
        Assert.Equal(TurnState.EndingTurn, _creature.TurnState);
        Assert.Equal(LogLevel.Warning, Assert.Single(_logger.Entries).Level);
    }

    [Fact]
    public void EndTurn_WhileStillPlaying_DoesNothing()
    {
        _processor.StartTurn(_hero, _world, _eventBag);

        Assert.False(_processor.EndTurn(_hero, _world, _eventBag));
        Assert.Same(_hero, _world.CurrentCharacter());
    }

    [Fact]
    public void EndTurn_AfterPassing_EndsItAndGivesTheTurnToTheNextOne()
    {
        _processor.StartTurn(_hero, _world, _eventBag);
        _hero.Pass(_world, _eventBag);

        Assert.True(_processor.EndTurn(_hero, _world, _eventBag));
        Assert.Equal(TurnState.WaitingForTurn, _hero.TurnState);
        Assert.Same(_creature, _world.CurrentCharacter());
    }

    [Fact]
    public void EndTurn_OfWhoDiedPlayingIt_OnlyGivesTheTurnToTheNextOne()
    {
        _world.AdvanceTurn();
        _processor.StartTurn(_creature, _world, _eventBag);
        _creature.Die(_world, _eventBag);

        Assert.True(_processor.EndTurn(_creature, _world, _eventBag));
        Assert.Equal(TurnState.PlayingTurn, _creature.TurnState);
        Assert.Same(_hero, _world.CurrentCharacter());
        Assert.Equal(1, _world.CurrentRound);
    }
}
