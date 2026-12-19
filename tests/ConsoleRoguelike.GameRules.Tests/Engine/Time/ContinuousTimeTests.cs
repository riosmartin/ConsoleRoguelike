using ConsoleRoguelike.GameRules.Engine.Time;

namespace ConsoleRoguelike.GameRules.Tests.Engine.Time;

/// <summary>
/// The rules of a tick, played through the <see cref="GameEngine"/>. The wolf is queued before the players, as the characters
/// of a generated world are.
/// </summary>
public class ContinuousTimeTests
{
    private readonly ContinuousTime _time = new ContinuousTime();
    private readonly EventBag _eventBag = new EventBag();
    private readonly TestCreature _wolf = new TestCreature("Wolf");
    private readonly TurnCountingPlayer _ana = new TurnCountingPlayer("Ana");
    private readonly TurnCountingPlayer _bo = new TurnCountingPlayer("Bo");
    private readonly TurnCountingPlayer _cy = new TurnCountingPlayer("Cy");
    private readonly List<(Character Performer, ActionResult Result)> _invalidActions = new List<(Character, ActionResult)>();
    private readonly World _world;
    private readonly GameEngine _engine;

    public ContinuousTimeTests()
    {
        _world = new TestWorldBuilder().WithInhabitant(_wolf, new Point(8, 8))
                                       .WithHero(_ana, new Point(1, 1))
                                       .WithPlayer(_bo, new Point(3, 3))
                                       .WithPlayer(_cy, new Point(5, 5))
                                       .Build();
        _world.SetTimeMode(TimeMode.Continuous);
        _engine = new GameEngine(_world);
        _engine.OnInvalidActionResult += (performer, action, result) => _invalidActions.Add((performer, result));
    }

    private int[] EndedTurns => new[] { _ana.EndedTurns, _bo.EndedTurns, _cy.EndedTurns };

    private static TileMap CreateMap(params TileInhabitant[] inhabitants)
    {
        TileMap map = new TestWorldBuilder().Build().CurrentMap;
        for (int i = 0; i < inhabitants.Length; i++)
        {
            map.AddInhabitant(inhabitants[i], new Point(9, 9 - i));
        }
        return map;
    }

    [Fact]
    public void Mode_IsContinuous_AndActionsReplaceTheOnesBefore()
    {
        Assert.Equal(TimeMode.Continuous, _time.Mode);
        Assert.True(_time.ReplacesActions);
    }

    [Fact]
    public void EveryLivingPlayer_CanAct_AndNobodyIsAwaited()
    {
        _bo.Die(_world, _eventBag);

        Assert.True(_time.CanAct(_world, _ana));
        Assert.False(_time.CanAct(_world, _bo));
        Assert.True(_time.CanAct(_world, _cy));
        Assert.Null(_time.GetAwaitedPlayer(_world));
    }

    [Fact]
    public void Next_WithoutATickToFinish_PlaysNothing()
    {
        _ana.SetNextAction(new PassAction());

        Assert.False(_engine.Next(_eventBag));
        Assert.True(_ana.HasNextAction);
        Assert.Equal(0, _wolf.GetActionCalls);
        Assert.Equal(0, _ana.GetBaseSkill(CharacterSkill.Perception));
    }

    [Fact]
    public void Tick_WithoutActions_EndsEveryTurnOnce_AndCountsOneRound()
    {
        Assert.True(_engine.Tick(_eventBag));

        Assert.Equal(new[] { 1, 1, 1 }, EndedTurns);
        Assert.Equal(1, _wolf.GetActionCalls);
        Assert.Equal(1, _world.CurrentRound);
        Assert.All(new Character[] { _ana, _bo, _cy, _wolf }, x => Assert.Equal(TurnState.WaitingForTurn, x.TurnState));
        Assert.True(_ana.GetBaseSkill(CharacterSkill.Perception) > 0);
    }

    [Fact]
    public void Tick_AFreeAnInvalidAndAMissingAction_AllEndTheTurn()
    {
        ScriptedAction free = new ScriptedAction(consumesTurn: false);
        ScriptedAction invalid = new ScriptedAction { ValidationResult = new InvalidTargetResult() };
        _ana.SetNextAction(free);
        _bo.SetNextAction(invalid);

        _engine.Tick(_eventBag);

        Assert.Equal(new[] { 1, 1, 1 }, EndedTurns);
        Assert.Equal(new Character[] { _ana }, free.Performers);
        Assert.Empty(invalid.Performers);
        Assert.Equal(new (Character, ActionResult)[] { (_bo, new InvalidTargetResult()) }, _invalidActions);
        Assert.Equal(1, _world.CurrentRound);
    }

    [Fact]
    public void Tick_AnNpcWithAFreeAction_GetsOnlyOne()
    {
        ScriptedAction free = new ScriptedAction(consumesTurn: false);
        _wolf.ActionProvider = _ => free;

        _engine.Tick(_eventBag);

        Assert.Equal(new Character[] { _wolf }, free.Performers);
        Assert.Equal(1, _world.CurrentRound);
    }

    [Fact]
    public void Tick_AtTheStartOfARound_PlaysThePlayersFirst_InTheSameCyclicOrder()
    {
        List<Character> order = new List<Character>();
        ScriptedAction record = new ScriptedAction(effect: (performer, world, eventBag) => order.Add(performer));
        _wolf.ActionProvider = _ => record;
        _ana.SetNextAction(record);
        _bo.SetNextAction(record);
        _cy.SetNextAction(record);

        _engine.Tick(_eventBag);

        Assert.Equal(new Character[] { _ana, _bo, _cy, _wolf }, order);
        Assert.Equal(new[] { _ana.Id, _bo.Id, _cy.Id, _wolf.Id }, _world.CaptureProgress().TurnQueue.Characters);
    }

    [Fact]
    public void Tick_AnActionThatAnEarlierPlayerMadeInvalid_IsNotPerformed_AndIsReported()
    {
        Point pile = new Point(3, 3);
        Item apple = TestItems.Create();
        _world.CurrentMap.AddItem(apple, pile, _eventBag);
        _ana.SetNextAction(new ScriptedAction(effect: (performer, world, eventBag) => world.CurrentMap.RemoveItem(apple, pile, eventBag)));
        _bo.SetNextAction(new LootItemsFromTileAction(new List<Item> { apple }, pile));

        _engine.Tick(_eventBag);

        Assert.False(_bo.HasItem(apple));
        (Character performer, ActionResult result) = Assert.Single(_invalidActions);
        Assert.Same(_bo, performer);
        Assert.IsType<ItemContainerNotFoundResult>(result);
        Assert.Equal(1, _bo.EndedTurns);
    }

    [Fact]
    public void Tick_AnActionThatBecameInvalid_CostsNothingButTheTurn()
    {
        TestUsableOnSelfItem potion = new TestUsableOnSelfItem();
        _bo.AddItem(potion);
        _ana.SetNextAction(new ScriptedAction(effect: (performer, world, eventBag) => _bo.RemoveItem(potion)));
        _bo.SetNextAction(new UseItemOnSelfAction(potion));

        _engine.Tick(_eventBag);

        Assert.Empty(potion.Calls);
        //Not the 15 food of the potion: only what the turn eats.
        Assert.Equal(100, _bo.GetResourceCurrentValue(CharacterResource.Food));
        Assert.Equal(1, _bo.EndedTurns);
    }

    [Fact]
    public void Tick_Travelling_StopsThere_ForTheNewMapToBePresented()
    {
        TestCreature newcomer = new TestCreature("Newcomer");
        TileMap destination = CreateMap(newcomer);
        ScriptedAction anaActs = new ScriptedAction();
        _ana.SetNextAction(anaActs);
        _bo.SetNextAction(ScriptedAction.Travel(destination));
        _cy.SetNextAction(new ScriptedAction());

        Assert.True(_engine.Tick(_eventBag));

        Assert.Same(destination, _world.CurrentMap);
        Assert.Equal(new Character[] { _ana }, anaActs.Performers);
        Assert.Equal(new[] { 1, 0, 0 }, EndedTurns);
        Assert.False(_cy.HasNextAction);
        Assert.Equal(0, _wolf.GetActionCalls + newcomer.GetActionCalls);
        Assert.Equal(0, _world.CurrentRound);
    }

    [Fact]
    public void Next_AfterTravelling_EndsTheTurnsLeftWithoutTheirActions_AndStartsTheNextRoundAtTheParty()
    {
        TestCreature newcomer = new TestCreature("Newcomer");
        ScriptedAction cyActs = new ScriptedAction();
        _bo.SetNextAction(ScriptedAction.Travel(CreateMap(newcomer)));
        _cy.SetNextAction(cyActs);
        _engine.Tick(_eventBag);

        Assert.True(_engine.Next(_eventBag));

        Assert.Equal(new[] { 1, 1, 1 }, EndedTurns);
        Assert.Empty(cyActs.Performers);
        Assert.Empty(_invalidActions);
        Assert.Equal(0, newcomer.GetActionCalls);
        Assert.Equal(1, _world.CurrentRound);
        Assert.Same(_bo, _world.CurrentCharacter());
        Assert.False(_engine.Next(_eventBag));

        _engine.Tick(_eventBag);

        Assert.Equal(new[] { 2, 2, 2 }, EndedTurns);
        Assert.Equal(1, newcomer.GetActionCalls);
    }

    [Fact]
    public void Next_AfterTravelling_WithAnotherEngine_StillKnowsTheTurnsLeft()
    {
        _bo.SetNextAction(ScriptedAction.Travel(CreateMap()));
        _engine.Tick(_eventBag);

        //The time systems keep no state: what is left to finish is all in the world.
        Assert.True(new GameEngine(_world).Next(_eventBag));

        Assert.Equal(new[] { 1, 1, 1 }, EndedTurns);
    }

    [Fact]
    public void Tick_TwoPlayersTakingDifferentExits_TheFirstInTheQueueWins()
    {
        TileMap first = CreateMap();
        ScriptedAction second = ScriptedAction.Travel(CreateMap());
        _ana.SetNextAction(ScriptedAction.Travel(first));
        _cy.SetNextAction(second);

        _engine.Tick(_eventBag);
        _engine.Next(_eventBag);

        Assert.Same(first, _world.CurrentMap);
        Assert.Empty(second.Performers);
        Assert.Empty(_invalidActions);
    }

    [Fact]
    public void Tick_RightAfterTravelling_OnlyFinishesThatTick()
    {
        TestCreature newcomer = new TestCreature("Newcomer");
        _ana.SetNextAction(ScriptedAction.Travel(CreateMap(newcomer)));
        _engine.Tick(_eventBag);

        Assert.True(_engine.Tick(_eventBag));

        Assert.Equal(new[] { 1, 1, 1 }, EndedTurns);
        Assert.Equal(0, newcomer.GetActionCalls);
        Assert.Equal(1, _world.CurrentRound);
    }

    [Fact]
    public void Next_AfterTravelling_ATravellerWhoStarves_DiesAndTheNextRoundStartsAtTheFront()
    {
        _bo.AlterResourceCurrentValue(CharacterResource.Food, -100, _eventBag);
        _bo.AlterResourceCurrentValue(CharacterResource.Hp, -99, _eventBag);
        _bo.SetNextAction(ScriptedAction.Travel(CreateMap()));
        _engine.Tick(_eventBag);

        _engine.Next(_eventBag);

        Assert.True(_bo.IsDead);
        Assert.Same(_ana, _world.CurrentCharacter());
        Assert.False(_world.CaptureProgress().TurnQueue.CurrentCharacterRemoved);
        _engine.Tick(_eventBag);
        Assert.Equal(new[] { 2, 1, 2 }, EndedTurns);
    }

    [Fact]
    public void Tick_APlayerKilledByItsOwnAction_LosesNobodyElsesTurn()
    {
        _ana.SetNextAction(new ScriptedAction(effect: (performer, world, eventBag) => _ana.Die(world, eventBag)));

        _engine.Tick(_eventBag);

        Assert.Equal(new[] { 0, 1, 1 }, EndedTurns);
        Assert.Equal(1, _wolf.GetActionCalls);
        Assert.Equal(1, _world.CurrentRound);
    }

    [Fact]
    public void Tick_APlayerKilledBeforeItsTurn_DoesNotPerformItsAction()
    {
        ScriptedAction boActs = new ScriptedAction();
        _ana.SetNextAction(new ScriptedAction(effect: (performer, world, eventBag) => _bo.Die(world, eventBag)));
        _bo.SetNextAction(boActs);

        _engine.Tick(_eventBag);

        Assert.Empty(boActs.Performers);
        Assert.False(_bo.HasNextAction);
        Assert.Equal(new[] { 1, 0, 1 }, EndedTurns);
    }

    [Fact]
    public void Tick_OnceEveryPlayerIsDead_StopsThereAndForGood()
    {
        ScriptedAction cyActs = new ScriptedAction();
        _ana.SetNextAction(new ScriptedAction(effect: (performer, world, eventBag) =>
        {
            _bo.Die(world, eventBag);
            _cy.Die(world, eventBag);
            _ana.Die(world, eventBag);
        }));
        _cy.SetNextAction(cyActs);

        Assert.True(_engine.Tick(_eventBag));
        Assert.False(_engine.Tick(_eventBag));
        Assert.False(_engine.Next(_eventBag));

        Assert.Empty(cyActs.Performers);
        Assert.Equal(0, _wolf.GetActionCalls);
    }

    [Fact]
    public void Tick_EveryPlayerDeadAndNobodyInTheQueue_DoesNothing()
    {
        World world = new TestWorldBuilder().WithHero(_ana, new Point(1, 1)).Build();
        world.SetTimeMode(TimeMode.Continuous);
        GameEngine engine = new GameEngine(world);
        _ana.Die(world, _eventBag);

        Assert.False(engine.Tick(_eventBag));
        Assert.False(engine.Next(_eventBag));
    }

    [Fact]
    public void Tick_AResurrectedPlayer_SurvivesTheTickItCameBackIn()
    {
        _bo.AlterResourceCurrentValue(CharacterResource.Food, -100, _eventBag);
        _bo.Die(_world, _eventBag);
        Headstone headstone = (Headstone)_world.CurrentMap.GetInhabitantAt(new Point(3, 3));
        _world.CurrentMap.MoveInhabitant(_ana, new Point(3, 2));
        _ana.SetNextAction(new ResurrectAction(headstone));

        _engine.Tick(_eventBag);

        Assert.False(_bo.IsDead);
        Assert.Equal(1, _bo.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Equal(new[] { 1, 1, 1 }, EndedTurns);
        Assert.Equal(new[] { _ana.Id, _bo.Id, _cy.Id, _wolf.Id }, _world.CaptureProgress().TurnQueue.Characters);
    }
}
