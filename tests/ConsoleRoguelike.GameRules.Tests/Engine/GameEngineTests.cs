using ConsoleRoguelike.Shared.Logging;

namespace ConsoleRoguelike.GameRules.Tests.Engine;

/// <summary>
/// The turn loop of <see cref="GameEngine.Next"/> (turn order after deaths is covered in <see cref="GameEngineTurnOrderTests"/>).
/// </summary>
public class GameEngineTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly TestPlayer _hero = new TestPlayer("Hero", maxHp: 100, maxSp: 100);
    private readonly List<(CharacterAction Action, ActionResult Result)> _invalidActions = new List<(CharacterAction, ActionResult)>();
    private readonly RecordingLogger _logger = new RecordingLogger();

    private GameEngine CreateEngine(World world)
    {
        GameEngine engine = new GameEngine(world, _logger);
        engine.OnInvalidActionResult += (_, action, result) => _invalidActions.Add((action, result));
        return engine;
    }

    private static TestCreature CreatePassingCreature(string name = "Passer")
    {
        return new TestCreature(name) { ActionProvider = _ => new PassAction() };
    }

    private static TestCreature CreatePacingCreature(int maxSp, int walkCost = 50)
    {
        int steps = 0;
        return new TestCreature("Pacer", maxSp: maxSp) { WalkCost = walkCost, ActionProvider = _ => new WalkAction(steps++ % 2 == 0 ? new Point(1, 0) : new Point(-1, 0)) };
    }

    [Fact]
    public void Constructor_NullLogger_Throws()
    {
        World world = new TestWorldBuilder().Build();

        Assert.Throws<ArgumentNullException>(() => new GameEngine(world, null));
    }

    [Fact]
    public void Constructor_ExposesTheWorld()
    {
        World world = new TestWorldBuilder().WithHero(_hero, new Point(1, 1)).Build();

        Assert.Same(world, new GameEngine(world).World);
    }

    [Fact]
    public void Next_HeroWithoutAction_StartsItsTurnAndWaits()
    {
        World world = new TestWorldBuilder().WithHero(_hero, new Point(1, 1)).Build();

        CreateEngine(world).Next(_eventBag);

        Assert.Same(_hero, world.CurrentCharacter());
        Assert.Equal(TurnState.PlayingTurn, _hero.TurnState);
        Assert.Equal(0, world.CurrentRound);
    }

    [Fact]
    public void Next_HeroQueuedAction_IsPerformedPaidAndReported()
    {
        World world = new TestWorldBuilder().WithHero(_hero, new Point(1, 1)).Build();
        GameEngine engine = CreateEngine(world);
        engine.Next(_eventBag);
        _hero.SetNextAction(new WalkAction(new Point(1, 0)));
        EventBag eventBag = new EventBag();

        engine.Next(eventBag);

        Assert.Equal(new Point(2, 1), world.CurrentMap.GetInhabitantPosition(_hero));
        Assert.Equal(50, _hero.GetResourceCurrentValue(CharacterResource.Sp));
        Assert.Contains(eventBag.Events, x => x is CharacterWalkedEvent);
        Assert.Contains(eventBag.Events, x => x is CharacterResourceCurrentValueChangedEvent changed && changed.Attribute == CharacterResource.Sp && changed.Delta == -50);
        Assert.Empty(_invalidActions);
    }

    [Fact]
    public void Next_CalledAgainDuringTheSameTurn_DoesNotRefillSp()
    {
        World world = new TestWorldBuilder().WithHero(_hero, new Point(1, 1)).Build();
        GameEngine engine = CreateEngine(world);
        engine.Next(_eventBag);
        _hero.SetNextAction(new WalkAction(new Point(1, 0)));
        engine.Next(_eventBag);

        engine.Next(_eventBag);

        Assert.Equal(50, _hero.GetResourceCurrentValue(CharacterResource.Sp));
        Assert.Equal(TurnState.PlayingTurn, _hero.TurnState);
    }

    [Fact]
    public void Next_HeroRunsOutOfSp_TheTurnPassesAutomatically()
    {
        TestPlayer hero = new TestPlayer("Hero", maxSp: 50);
        World world = new TestWorldBuilder().WithHero(hero, new Point(1, 1)).Build();
        GameEngine engine = CreateEngine(world);
        engine.Next(_eventBag);
        hero.SetNextAction(new WalkAction(new Point(1, 0)));

        engine.Next(_eventBag);

        Assert.Equal(1, world.CurrentRound);
        Assert.Equal(TurnState.PlayingTurn, hero.TurnState);
        Assert.Equal(50, hero.GetResourceCurrentValue(CharacterResource.Sp));
    }

    [Fact]
    public void Next_InvalidAction_IsReportedAndNotPerformed()
    {
        World world = new TestWorldBuilder().WithHero(_hero, new Point(1, 1)).WithTile(new Point(2, 1), Tile.StoneWall).Build();
        GameEngine engine = CreateEngine(world);
        engine.Next(_eventBag);
        WalkAction walkIntoWall = new WalkAction(new Point(1, 0));
        _hero.SetNextAction(walkIntoWall);
        EventBag eventBag = new EventBag();

        engine.Next(eventBag);

        (CharacterAction action, ActionResult result) = Assert.Single(_invalidActions);
        Assert.Same(walkIntoWall, action);
        Assert.IsType<InvalidMovementResult>(result);
        Assert.Equal(new Point(1, 1), world.CurrentMap.GetInhabitantPosition(_hero));
        Assert.Equal(100, _hero.GetResourceCurrentValue(CharacterResource.Sp));
        Assert.Empty(eventBag.Events);
        Assert.Same(_hero, world.CurrentCharacter());
    }

    [Fact]
    public void Next_ActionWithoutEnoughResources_IsReportedAndNotPerformed()
    {
        World world = new TestWorldBuilder().WithHero(_hero, new Point(1, 1)).Build();
        GameEngine engine = CreateEngine(world);
        engine.Next(_eventBag);
        TestSelfTargetAbility ability = new TestSelfTargetAbility();
        _hero.SetNextAction(new CastSelfTargetAbilityAction(ability));

        engine.Next(_eventBag);

        Assert.IsType<NotEnoughResourcesResult>(Assert.Single(_invalidActions).Result);
        Assert.Empty(ability.Casters);
        Assert.Equal(100, _hero.GetResourceCurrentValue(CharacterResource.Sp));
    }

    [Fact]
    public void Next_HeroPasses_EveryOtherCharacterPlaysUntilTheHeroIsBack()
    {
        TestCreature first = CreatePassingCreature("First");
        TestCreature second = CreatePassingCreature("Second");
        World world = new TestWorldBuilder().WithHero(_hero, new Point(1, 1)).WithInhabitant(first, new Point(3, 3)).WithInhabitant(second, new Point(5, 5)).Build();
        GameEngine engine = CreateEngine(world);
        engine.Next(_eventBag);
        _hero.SetNextAction(new PassAction());

        engine.Next(_eventBag);

        Assert.Equal(1, first.GetActionCalls);
        Assert.Equal(1, second.GetActionCalls);
        Assert.Same(_hero, world.CurrentCharacter());
        Assert.Equal(1, world.CurrentRound);
    }

    [Fact]
    public void Next_CharacterKeepsActingWhileItHasSp()
    {
        TestCreature pacer = CreatePacingCreature(maxSp: 100);
        World world = new TestWorldBuilder().WithInhabitant(pacer, new Point(4, 4)).WithHero(_hero, new Point(1, 1)).Build();

        CreateEngine(world).Next(_eventBag);

        Assert.Equal(2, _eventBag.Events.OfType<CharacterWalkedEvent>().Count());
        Assert.Equal(2, pacer.GetActionCalls);
        Assert.Equal(new Point(4, 4), world.CurrentMap.GetInhabitantPosition(pacer));
    }

    [Fact]
    public void Next_SpSpentBeyondZero_IsCarriedIntoTheNextTurn()
    {
        TestCreature pacer = CreatePacingCreature(maxSp: 60);
        World world = new TestWorldBuilder().WithInhabitant(pacer, new Point(4, 4)).WithHero(_hero, new Point(1, 1)).Build();
        GameEngine engine = CreateEngine(world);

        engine.Next(_eventBag);
        Assert.Equal(-40, pacer.GetResourceCurrentValue(CharacterResource.Sp));
        Assert.Equal(2, _eventBag.Events.OfType<CharacterWalkedEvent>().Count());

        _hero.SetNextAction(new PassAction());
        engine.Next(_eventBag);

        Assert.Equal(-30, pacer.GetResourceCurrentValue(CharacterResource.Sp));
        Assert.Equal(3, _eventBag.Events.OfType<CharacterWalkedEvent>().Count());
    }

    [Fact]
    public void Next_NoPlayerToWaitFor_PlaysOneRound()
    {
        TestCreature first = CreatePassingCreature("First");
        TestCreature second = CreatePassingCreature("Second");
        World world = new TestWorldBuilder().WithInhabitant(first, new Point(1, 1)).WithInhabitant(second, new Point(2, 2)).Build();

        CreateEngine(world).Next(_eventBag);

        Assert.Equal(1, first.GetActionCalls);
        Assert.Equal(1, second.GetActionCalls);
        Assert.Equal(1, world.CurrentRound);
    }

    [Theory]
    [InlineData(80, 0, 1)]
    [InlineData(10, 750, 8)]
    public void Next_MoreThanFiftyTurnsUntilAPlayerCanAct_GivesTheTurnBack(int creatures, int spDebt, int expectedRound)
    {
        TestWorldBuilder builder = new TestWorldBuilder().WithSize(20, 10).WithHero(_hero, new Point(0, 0));
        for (int i = 1; i <= creatures; i++)
        {
            builder.WithInhabitant(CreatePassingCreature(), new Point(i % 20, i / 20));
        }
        World world = builder.Build();
        GameEngine engine = CreateEngine(world);
        engine.Next(_eventBag);

        _hero.AlterResourceCurrentValue(CharacterResource.Sp, -_hero.GetResourceCurrentValue(CharacterResource.Sp) - spDebt, _eventBag);
        engine.Next(_eventBag);

        Assert.Same(_hero, world.CurrentCharacter());
        Assert.Equal(TurnState.PlayingTurn, _hero.TurnState);
        Assert.Equal(expectedRound, world.CurrentRound);
    }

    [Fact]
    public void Next_ManyRounds_OnlyTheHeroConsumesFoodEveryTenRounds()
    {
        TestCreature creature = CreatePassingCreature();
        World world = new TestWorldBuilder().WithHero(_hero, new Point(5, 5)).WithInhabitant(creature, new Point(1, 1)).Build();
        GameEngine engine = CreateEngine(world);

        for (int i = 0; i < 50; i++)
        {
            _hero.SetNextAction(new PassAction());
            engine.Next(_eventBag);
        }

        Assert.Equal(50, world.CurrentRound);
        Assert.Equal(95, _hero.GetResourceCurrentValue(CharacterResource.Food));
        Assert.Equal(100, creature.GetResourceCurrentValue(CharacterResource.Food));
    }

    [Theory]
    [InlineData(100, 50, 2)]
    [InlineData(50, 25, 2)]
    [InlineData(75, 25, 3)]
    public void Next_CheaperWalk_TakesMoreStepsPerTurn(int maxSp, int walkCost, int expectedSteps)
    {
        TestCreature pacer = CreatePacingCreature(maxSp, walkCost);
        World world = new TestWorldBuilder().WithInhabitant(pacer, new Point(1, 1)).WithHero(_hero, new Point(5, 5)).Build();

        CreateEngine(world).Next(_eventBag);

        Assert.Equal(expectedSteps, _eventBag.Events.OfType<CharacterWalkedEvent>().Count());
    }

    [Fact]
    public void Next_HeroKillsACharacter_ItNoLongerTakesTurns()
    {
        TestCreature victim = new TestCreature("Victim", maxHp: 1) { ActionProvider = _ => new PassAction() };
        TestCreature bystander = CreatePassingCreature("Bystander");
        World world = new TestWorldBuilder().WithHero(_hero, new Point(1, 1)).WithInhabitant(victim, new Point(1, 2)).WithInhabitant(bystander, new Point(5, 5)).Build();
        GameEngine engine = CreateEngine(world);
        engine.Next(_eventBag);
        _hero.SetNextAction(new MeleeAttackAction(new Point(1, 2)));
        engine.Next(_eventBag);
        _hero.SetNextAction(new PassAction());

        engine.Next(_eventBag);

        Assert.False(world.CurrentMap.InhabitantExists(victim));
        Assert.Equal(0, victim.GetActionCalls);
        Assert.Equal(1, bystander.GetActionCalls);
        Assert.Same(_hero, world.CurrentCharacter());
    }

    [Fact]
    public void Next_AiCharacterWithAnInvalidAction_DoesNotHangTheGame()
    {
        TestCreature stubborn = new TestCreature("Stubborn") { ActionProvider = _ => new WalkAction(new Point(5, 0)) };
        World world = new TestWorldBuilder().WithInhabitant(stubborn, new Point(1, 1)).WithHero(_hero, new Point(3, 3)).Build();
        GameEngine engine = CreateEngine(world);

        Task next = Task.Run(() => engine.Next(_eventBag));

        Assert.True(next.Wait(TimeSpan.FromSeconds(5)), "GameEngine.Next did not return");
        Assert.Same(_hero, world.CurrentCharacter());
    }

    [Fact]
    public void Next_AiCharacterWithAnInvalidAction_SkipsItsTurn()
    {
        TestCreature stubborn = new TestCreature("Stubborn") { ActionProvider = _ => new WalkAction(new Point(5, 0)) };
        TestCreature follower = CreatePassingCreature("Follower");
        World world = new TestWorldBuilder().WithInhabitant(stubborn, new Point(1, 1)).WithInhabitant(follower, new Point(6, 6)).WithHero(_hero, new Point(3, 3)).Build();

        CreateEngine(world).Next(_eventBag);

        Assert.Equal(1, stubborn.GetActionCalls);
        Assert.Equal(TurnState.WaitingForTurn, stubborn.TurnState);
        Assert.Equal(new Point(1, 1), world.CurrentMap.GetInhabitantPosition(stubborn));
        Assert.Equal(100, stubborn.GetResourceCurrentValue(CharacterResource.Sp));
        Assert.Equal(1, follower.GetActionCalls);
        Assert.Same(_hero, world.CurrentCharacter());
    }

    [Fact]
    public void Next_AiCharacterWithAnInvalidAction_IsStillReportedOnce()
    {
        WalkAction invalidWalk = new WalkAction(new Point(5, 0));
        TestCreature stubborn = new TestCreature("Stubborn") { ActionProvider = _ => invalidWalk };
        World world = new TestWorldBuilder().WithInhabitant(stubborn, new Point(1, 1)).WithHero(_hero, new Point(3, 3)).Build();

        CreateEngine(world).Next(_eventBag);

        (CharacterAction action, ActionResult result) = Assert.Single(_invalidActions);
        Assert.Same(invalidWalk, action);
        Assert.IsType<OutOfRangeResult>(result);
    }

    [Fact]
    public void Next_AiCharacterWithAnInvalidAction_LogsAWarningWithTheActionAndTheResult()
    {
        TestCreature stubborn = new TestCreature("Stubborn") { ActionProvider = _ => new WalkAction(new Point(5, 0)) };
        World world = new TestWorldBuilder().WithInhabitant(stubborn, new Point(1, 1)).WithHero(_hero, new Point(3, 3)).Build();

        CreateEngine(world).Next(_eventBag);

        (LogLevel level, string message) = Assert.Single(_logger.Entries);
        Assert.Equal(LogLevel.Warning, level);
        Assert.Contains("Stubborn", message);
        Assert.Contains(stubborn.Id.ToString(), message);
        Assert.Contains($"WalkAction {{ Direction = {new Point(5, 0)} }}", message);
        Assert.Contains(new OutOfRangeResult().ToString(), message);
    }

    [Fact]
    public void Next_AiCharacterWithoutEnoughResources_SkipsItsTurnAndLogsAWarning()
    {
        TestSelfTargetAbility ability = new TestSelfTargetAbility();
        TestCreature caster = new TestCreature("Caster") { ActionProvider = _ => new CastSelfTargetAbilityAction(ability) };
        World world = new TestWorldBuilder().WithInhabitant(caster, new Point(1, 1)).WithHero(_hero, new Point(3, 3)).Build();

        CreateEngine(world).Next(_eventBag);

        Assert.Empty(ability.Casters);
        Assert.Equal(1, caster.GetActionCalls);
        Assert.Same(_hero, world.CurrentCharacter());
        (LogLevel level, string message) = Assert.Single(_logger.Entries);
        Assert.Equal(LogLevel.Warning, level);
        Assert.Contains("CastSelfTargetAbilityAction", message);
        Assert.Contains(nameof(NotEnoughResourcesResult), message);
    }

    [Fact]
    public void Next_AiCharacterWithAnInvalidAction_IsAskedAgainOnItsNextTurn()
    {
        int calls = 0;
        TestCreature learner = new TestCreature("Learner") { ActionProvider = _ => calls++ == 0 ? new WalkAction(new Point(5, 0)) : new WalkAction(new Point(1, 0)) };
        World world = new TestWorldBuilder().WithInhabitant(learner, new Point(1, 1)).WithHero(_hero, new Point(3, 3)).Build();
        GameEngine engine = CreateEngine(world);
        engine.Next(_eventBag);
        _hero.SetNextAction(new PassAction());

        engine.Next(_eventBag);

        Assert.Equal(new Point(3, 1), world.CurrentMap.GetInhabitantPosition(learner));
        Assert.Single(_logger.Entries);
    }

    [Fact]
    public void Next_PlayerWithAnInvalidAction_KeepsItsTurnWithoutLogging()
    {
        World world = new TestWorldBuilder().WithHero(_hero, new Point(1, 1)).Build();
        GameEngine engine = CreateEngine(world);
        engine.Next(_eventBag);
        _hero.SetNextAction(new WalkAction(new Point(5, 0)));

        engine.Next(_eventBag);

        Assert.Single(_invalidActions);
        Assert.Empty(_logger.Entries);
        Assert.Equal(TurnState.PlayingTurn, _hero.TurnState);
        Assert.Same(_hero, world.CurrentCharacter());
    }

    [Fact]
    public void Next_WithoutLogger_SkipsTheInvalidAiTurnSilently()
    {
        TestCreature stubborn = new TestCreature("Stubborn") { ActionProvider = _ => new WalkAction(new Point(5, 0)) };
        World world = new TestWorldBuilder().WithInhabitant(stubborn, new Point(1, 1)).WithHero(_hero, new Point(3, 3)).Build();

        new GameEngine(world).Next(_eventBag);

        Assert.Same(_hero, world.CurrentCharacter());
    }

    [Fact]
    public void Next_HeroWalks_UpdatesWhatItSees()
    {
        World world = new TestWorldBuilder().WithSize(20, 1).WithHero(_hero, new Point(6, 0)).Build();
        _hero.SetNextAction(new WalkAction(new Point(1, 0)));

        CreateEngine(world).Next(_eventBag);

        Assert.Equal(TileVisibility.Explored, world.CurrentMap.GetVisibility(new Point(0, 0)));
        Assert.Equal(TileVisibility.Visible, world.CurrentMap.GetVisibility(new Point(1, 0)));
        Assert.Equal(TileVisibility.Visible, world.CurrentMap.GetVisibility(new Point(13, 0)));
    }

    [Fact]
    public void Next_HeroEquipsAndUnequipsAVisionItem_UpdatesWhatItSees()
    {
        Point farTile = new Point(BaseCharacter.BaseVisionRange + 2, 0);
        TestEquipment lantern = new TestEquipment(BodyPart.OffHand);
        lantern.AddCharacterMutator(new StatMutator(CharacterStat.VisionRange, 2));
        _hero.AddItem(lantern);
        World world = new TestWorldBuilder().WithSize(20, 1).WithHero(_hero, new Point(0, 0)).Build();
        GameEngine engine = CreateEngine(world);
        Assert.Equal(TileVisibility.Hidden, world.CurrentMap.GetVisibility(farTile));

        _hero.SetNextAction(new EquipItemAction(lantern, BodyPart.OffHand));
        engine.Next(_eventBag);
        Assert.Equal(TileVisibility.Visible, world.CurrentMap.GetVisibility(farTile));

        _hero.SetNextAction(new UnequipItemAction(BodyPart.OffHand));
        engine.Next(_eventBag);
        Assert.Equal(TileVisibility.Explored, world.CurrentMap.GetVisibility(farTile));
    }
}
