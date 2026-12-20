using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.GameRules.Tests.Engine.Time;

/// <summary>
/// <see cref="GameEngine.SetTimeMode"/>, with a wolf queued before the players and a bear after them.
/// </summary>
public class TimeModeSwitchTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly TestCreature _wolf = new TestCreature("Wolf") { ActionProvider = _ => new PassAction() };
    private readonly TestCreature _bear = new TestCreature("Bear") { ActionProvider = _ => new PassAction() };
    private readonly TurnCountingPlayer _ana = new TurnCountingPlayer("Ana");
    private readonly TurnCountingPlayer _bo = new TurnCountingPlayer("Bo");
    private readonly World _world;
    private readonly GameEngine _engine;

    public TimeModeSwitchTests()
    {
        _world = new TestWorldBuilder().WithInhabitant(_wolf, new Point(8, 8))
                                       .WithHero(_ana, new Point(1, 1))
                                       .WithPlayer(_bo, new Point(3, 3))
                                       .WithInhabitant(_bear, new Point(6, 6))
                                       .Build();
        _engine = new GameEngine(_world);
    }

    private int NpcTurns => _wolf.GetActionCalls + _bear.GetActionCalls;

    private PlayerCharacter AwaitedPlayer => TimeSystems.Get(_world.TimeMode).GetAwaitedPlayer(_world);

    private bool Switch(TimeMode timeMode)
    {
        return _engine.SetTimeMode(timeMode, _ana, _eventBag);
    }

    [Fact]
    public void AttackInContinuousTime_StopsBeforeAnotherCreatureActs()
    {
        _world.SetTimeMode(TimeMode.Continuous);
        _bear.ActionProvider = _ => new ScriptedAction(effect: (attacker, world, events) =>
            _ana.ReceiveAttack(new Attack(attacker, AttackType.Magic, DamageType.Magical, 1, 2000, 0, null), world, events));

        _engine.Tick(_eventBag);

        Assert.Equal(TimeMode.TurnBased, _world.TimeMode);
        Assert.Single(_eventBag.Events.OfType<CombatTimeModeChangedEvent>());
        Assert.Same(_ana, AwaitedPlayer);
        Assert.Equal(1, _bear.GetActionCalls);
        Assert.Equal(0, _wolf.GetActionCalls);
    }

    [Fact]
    public void Switching_ChangesTheMode_AndSaysWhoDidIt()
    {
        Assert.True(Switch(TimeMode.Continuous));

        Assert.Equal(TimeMode.Continuous, _world.TimeMode);
        TimeModeChangedEvent changed = Assert.Single(_eventBag.Events.OfType<TimeModeChangedEvent>());
        Assert.Equal(TimeMode.Continuous, changed.TimeMode);
        Assert.Same(_ana, changed.ChangedBy);
    }

    [Fact]
    public void SwitchingToTheSameMode_DoesNothing()
    {
        _engine.Next(_eventBag);
        _ana.SetNextAction(new PassAction());

        Assert.False(Switch(TimeMode.TurnBased));

        Assert.True(_ana.HasNextAction);
        Assert.Empty(_eventBag.Events.OfType<TimeModeChangedEvent>());
    }

    [Fact]
    public void ToContinuous_InTheMiddleOfARound_TheFirstTickOnlyPlaysTheRest()
    {
        _engine.Next(_eventBag);
        _ana.SetNextAction(new PassAction());
        _engine.Next(_eventBag);
        Switch(TimeMode.Continuous);

        _engine.Tick(_eventBag);

        Assert.Equal((1, 1), (_ana.EndedTurns, _bo.EndedTurns));
        Assert.Equal((1, 1), (_wolf.GetActionCalls, _bear.GetActionCalls));
        Assert.Equal(1, _world.CurrentRound);
    }

    [Fact]
    public void ToContinuous_AfterAFreeAction_ThatPlayerStillGetsItsActionOfTheTick()
    {
        _engine.Next(_eventBag);
        _ana.SetNextAction(new ScriptedAction(consumesTurn: false));
        _engine.Next(_eventBag);
        Switch(TimeMode.Continuous);
        ScriptedAction action = new ScriptedAction();
        _ana.SetNextAction(action);

        _engine.Tick(_eventBag);

        Assert.Equal(new Character[] { _ana }, action.Performers);
        Assert.Equal(1, _ana.EndedTurns);
    }

    [Fact]
    public void ToTurnBased_BeforeTheFirstTickOfAGame_AwaitsAPlayerWithoutAnNpcMoving()
    {
        _world.SetTimeMode(TimeMode.Continuous);

        Switch(TimeMode.TurnBased);

        Assert.Equal(0, NpcTurns);
        Assert.Same(_ana, AwaitedPlayer);
    }

    [Fact]
    public void ToTurnBased_RightAfterTheTickThatFinishedAPartialRound_PlaysNoNpc()
    {
        _engine.Next(_eventBag);
        Switch(TimeMode.Continuous);
        _engine.Tick(_eventBag);
        int npcTurns = NpcTurns;

        Switch(TimeMode.TurnBased);

        Assert.Equal(npcTurns, NpcTurns);
        Assert.Same(_ana, AwaitedPlayer);
    }

    [Fact]
    public void ToTurnBased_AfterAWholeTick_PlaysNoNpc()
    {
        _world.SetTimeMode(TimeMode.Continuous);
        _engine.Tick(_eventBag);
        int npcTurns = NpcTurns;

        Switch(TimeMode.TurnBased);

        Assert.Equal(npcTurns, NpcTurns);
        Assert.Same(_ana, AwaitedPlayer);
    }

    [Fact]
    public void ToTurnBased_DiscardsWhatWasQueued()
    {
        _engine.Next(_eventBag);
        Switch(TimeMode.Continuous);
        ScriptedAction anaActs = new ScriptedAction();
        ScriptedAction boActs = new ScriptedAction();
        _ana.SetNextAction(anaActs);
        _bo.SetNextAction(boActs);

        Switch(TimeMode.TurnBased);
        _engine.Next(_eventBag);

        Assert.False(_ana.HasNextAction);
        Assert.False(_bo.HasNextAction);
        Assert.Empty(anaActs.Performers.Concat(boActs.Performers));
    }

    [Fact]
    public void SwitchedBackBeforeAnyTick_TheQueueIsAsItWasLeft()
    {
        _engine.Next(_eventBag);
        _ana.SetNextAction(new PassAction());
        _engine.Next(_eventBag);
        TurnQueueState before = _world.CaptureProgress().TurnQueue;

        Switch(TimeMode.Continuous);
        Switch(TimeMode.TurnBased);

        TurnQueueState after = _world.CaptureProgress().TurnQueue;
        Assert.Equal(before.Characters, after.Characters);
        Assert.Equal(before.CurrentIndex, after.CurrentIndex);
        Assert.Same(_bo, AwaitedPlayer);
        Assert.Equal(1, NpcTurns);
    }

    [Fact]
    public void ToTurnBased_WithATravelledTickToFinish_FinishesItFirst()
    {
        TestCreature newcomer = new TestCreature("Newcomer") { ActionProvider = _ => new PassAction() };
        TileMap destination = new TestWorldBuilder().WithInhabitant(newcomer, new Point(9, 9)).Build().CurrentMap;
        _world.SetTimeMode(TimeMode.Continuous);
        _ana.SetNextAction(ScriptedAction.Travel(destination));
        _engine.Tick(_eventBag);

        Switch(TimeMode.TurnBased);

        Assert.Equal((1, 1), (_ana.EndedTurns, _bo.EndedTurns));
        Assert.Equal(0, newcomer.GetActionCalls);
        Assert.Equal(1, _world.CurrentRound);
        Assert.Same(_ana, AwaitedPlayer);
    }

    [Fact]
    public void ToContinuous_WithATravelledTurnToFinish_LosesNobodysTurn()
    {
        TileMap destination = new TestWorldBuilder().Build().CurrentMap;
        _engine.Next(_eventBag);
        _ana.SetNextAction(ScriptedAction.Travel(destination));
        _engine.Next(_eventBag);

        Switch(TimeMode.Continuous);
        ScriptedAction boActs = new ScriptedAction();
        _bo.SetNextAction(boActs);
        _engine.Tick(_eventBag);

        Assert.Equal(new Character[] { _bo }, boActs.Performers);
        Assert.Equal((1, 1), (_ana.EndedTurns, _bo.EndedTurns));
        Assert.Equal(1, _world.CurrentRound);
    }

    [Fact]
    public void Switching_OnceEveryPlayerIsDead_PlaysNothing()
    {
        World world = new TestWorldBuilder().WithHero(_ana, new Point(1, 1)).Build();
        world.SetTimeMode(TimeMode.Continuous);
        _ana.Die(world, _eventBag);

        Assert.True(new GameEngine(world).SetTimeMode(TimeMode.TurnBased, _ana, _eventBag));
        Assert.Equal(0, world.CurrentRound);
    }
}
