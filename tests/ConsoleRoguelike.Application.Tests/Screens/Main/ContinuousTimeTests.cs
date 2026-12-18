using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Main.States;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Characters.Conversations.Choices;
using ConsoleRoguelike.Demo.Inhabitants.Banking;
using ConsoleRoguelike.Demo.Items.Instances.Wands;
using ConsoleRoguelike.Demo.Skills.Abilities.RedMagic;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.Shared.Logging;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Screens.Main;

/// <summary>
/// The map screen in continuous time: the key and the button that switch, the panel and the log, input while time passes,
/// conversations, queued steps and targets that move.
/// </summary>
[Collection(SadConsoleCollection.Name)]
public class ContinuousTimeTests
{
    private static readonly TimeSpan Frame = TimeSpan.FromMilliseconds(16);
    private static readonly Point HeroPosition = new Point(5, 5);

    private readonly TestWorldBuilder _builder = new TestWorldBuilder();

    private (RootScreen Root, LocalGameSession Session) Create(TimeMode timeMode = TimeMode.Continuous)
    {
        World world = _builder.Build();
        world.SetTimeMode(timeMode);
        LocalGameSession session = new LocalGameSession(world, new NullLogger());
        return (GameScreens.Create(session), session);
    }

    private (RootScreen Root, TestGameSession Session, Hero Bo) CreateWithBo(TimeMode timeMode = TimeMode.Continuous)
    {
        Hero bo = new Hero(Guid.NewGuid(), "Bo", 100);
        World world = _builder.WithPlayer(bo, new Point(7, 8)).Build();
        world.SetTimeMode(timeMode);
        TestGameSession session = new TestGameSession(world);
        return (GameScreens.Create(session), session, bo);
    }

    private static void Tick(RootScreen root, LocalGameSession session)
    {
        session.Tick();
        GameLoop.Settle(root);
    }

    private static void PressTab(RootScreen root)
    {
        root.ProcessKeyboard(KeyboardInput.Press());
        GameScreens.Press(root, Keys.Tab);
    }

    private static void PressKey(RootScreen root, Keys key)
    {
        root.ProcessKeyboard(KeyboardInput.Press());
        GameScreens.Press(root, key);
    }

    private static Point HeroAt(RootScreen root)
    {
        return root.World.CurrentMap.GetInhabitantPosition(root.Session.Hero);
    }

    private static List<string> Panel(RootScreen root)
    {
        return ScreenText.Lines(root.MainScreen.InhabitantInfoScreen);
    }

    private static bool PanelShows(RootScreen root, string text)
    {
        return Panel(root).Any(x => x.Contains(text));
    }

    private static void ClickTheButton(RootScreen root)
    {
        ScreenSurface panel = root.MainScreen.InhabitantInfoScreen.ContainedScreen;
        MouseInput.Click(panel, new Point(12, panel.Height - 3));
        GameLoop.Settle(root);
    }

    private static ScreenSurface MapSurface(RootScreen root)
    {
        return (ScreenSurface)root.MainScreen.MapScreen.ContainedScreen.Children[0];
    }

    private static void MoveAndPresent(RootScreen root, TileInhabitant inhabitant, Point position)
    {
        Point previous = root.World.CurrentMap.GetInhabitantPosition(inhabitant);
        root.World.CurrentMap.MoveInhabitant(inhabitant, position);
        root.World.UpdateVisibility();
        EventBag eventBag = new EventBag();
        eventBag.AddEvent(new CharacterWalkedEvent((Character)inhabitant, previous, position));
        GameScreens.Present(root, eventBag);
    }

    [Fact]
    public void Tab_SwitchesBothWays_AndTheLogAndPanelSayIt()
    {
        (RootScreen root, _) = Create(TimeMode.TurnBased);
        Assert.True(PanelShows(root, "Turn-based time"));

        PressTab(root);

        Assert.Equal(TimeMode.Continuous, root.World.TimeMode);
        Assert.True(PanelShows(root, "Continuous time"));
        Assert.Contains("You switched to continuous time", GameScreens.LogText(root));

        PressTab(root);

        Assert.Equal(TimeMode.TurnBased, root.World.TimeMode);
        Assert.Contains("You switched to turn-based time", GameScreens.LogText(root));
    }

    [Fact]
    public void F1SlowsAndF2Hastens_StoppingAtTheLimits_AndTheLogAndPanelSayIt()
    {
        (RootScreen root, _) = Create();
        Assert.True(PanelShows(root, "[F1][F2] Speed 1"));

        PressKey(root, Keys.F1);
        PressKey(root, Keys.F1);
        PressKey(root, Keys.F1);

        Assert.Equal(3, root.World.Speed);
        Assert.True(PanelShows(root, "[F1][F2] Speed 3"));
        Assert.Equal(2, ScreenText.Lines(root.MainScreen.LogScreen).Count(x => x.Contains("You set the speed to")));

        PressKey(root, Keys.F2);

        Assert.Equal(2, root.World.Speed);
        Assert.Contains("You set the speed to 2", GameScreens.LogText(root));
    }

    [Fact]
    public void F2_AtTheFastestSpeed_DoesNothing()
    {
        (RootScreen root, _) = Create();

        PressKey(root, Keys.F2);

        Assert.Equal(GameSpeed.Fastest, root.World.Speed);
        Assert.DoesNotContain("speed", GameScreens.LogText(root));
    }

    [Fact]
    public void AnotherPlayerChangesTheSpeed_TheLogSaysWho()
    {
        (RootScreen root, _, Hero bo) = CreateWithBo();
        root.World.SetSpeed(3);
        EventBag eventBag = new EventBag();
        eventBag.AddEvent(new GameSpeedChangedEvent(3, bo));

        GameScreens.Present(root, eventBag);

        Assert.Contains("Bo set the speed to 3", GameScreens.LogText(root));
    }

    [Fact]
    public void AnAnimation_IsToldWhileItPlays_SoTheClockWaits()
    {
        (RootScreen root, TestGameSession session, Hero bo) = CreateWithBo();
        EventBag eventBag = new EventBag();
        eventBag.AddEvent(new MeleeAttackEvent(bo, root.Session.Hero, new AttackResult(1)));
        root.EventPresentationEngine.AddEvents(eventBag);

        root.MainScreen.Update(Frame);
        Assert.True(session.IsPresenting);
        GameLoop.Settle(root);

        Assert.False(session.IsPresenting);
    }

    [Fact]
    public void InTurnBasedTime_AnAnimation_IsNotTold()
    {
        (RootScreen root, TestGameSession session, Hero bo) = CreateWithBo(TimeMode.TurnBased);
        EventBag eventBag = new EventBag();
        eventBag.AddEvent(new MeleeAttackEvent(bo, root.Session.Hero, new AttackResult(1)));
        root.EventPresentationEngine.AddEvents(eventBag);

        root.MainScreen.Update(Frame);

        Assert.True(root.EventPresentationEngine.IsPresenting);
        Assert.False(session.IsPresenting);
    }

    [Fact]
    public void Tab_Held_SwitchesOnce_UntilItIsReleased()
    {
        (RootScreen root, _) = Create();
        try
        {
            root.ProcessKeyboard(KeyboardInput.Hold(TimeSpan.Zero));
            for (int i = 0; i < 60; i++)
            {
                root.ProcessKeyboard(KeyboardInput.Hold(TimeSpan.FromMilliseconds(50), Keys.Tab));
                GameLoop.Settle(root);
            }
            Assert.Single(ScreenText.Lines(root.MainScreen.LogScreen), x => x.Contains("You switched"));
            Assert.Equal(TimeMode.TurnBased, root.World.TimeMode);

            root.ProcessKeyboard(KeyboardInput.Hold(TimeSpan.FromMilliseconds(16)));
            root.ProcessKeyboard(KeyboardInput.Hold(TimeSpan.FromMilliseconds(16), Keys.Tab));
            GameLoop.Settle(root);

            Assert.Equal(TimeMode.Continuous, root.World.TimeMode);
        }
        finally
        {
            KeyboardInput.Hold(TimeSpan.Zero);
        }
    }

    [Fact]
    public void Tab_HeldWhenTheMapOpens_HasToBePressedAgain()
    {
        (RootScreen root, _) = Create();
        root.OpenInventory();
        try
        {
            KeyboardInput.Hold(TimeSpan.FromSeconds(1), Keys.Tab);
            root.OpenMainScreen();
            for (int i = 0; i < 30; i++)
            {
                root.ProcessKeyboard(KeyboardInput.Hold(TimeSpan.FromMilliseconds(50), Keys.Tab));
                GameLoop.Settle(root);
            }

            Assert.Equal(TimeMode.Continuous, root.World.TimeMode);
        }
        finally
        {
            KeyboardInput.Hold(TimeSpan.Zero);
        }
    }

    [Theory]
    [InlineData(typeof(LookAtState))]
    [InlineData(typeof(AttackState))]
    [InlineData(typeof(StealingState))]
    public void Tab_WorksWhileTargetingOrLooking(Type stateType)
    {
        (RootScreen root, _) = Create();
        root.MainScreen.SetState((MainScreenState)Activator.CreateInstance(stateType, root.MainScreen, root.World, root));

        if (stateType == typeof(LookAtState))
            GameScreens.Press(root, Keys.LeftShift, Keys.Tab);
        else
            PressTab(root);

        Assert.Equal(TimeMode.TurnBased, root.World.TimeMode);
        Assert.IsType(stateType, root.MainScreen.State);
    }

    [Fact]
    public void Tab_AndTheButton_DoNothingInAConversation()
    {
        _builder.WithInhabitant(new Blacksmith(Guid.NewGuid(), "Rickard"), new Point(6, 5));
        (RootScreen root, _) = Create();
        GameScreens.Press(root, Keys.D);
        Assert.IsType<DialogState>(root.MainScreen.State);

        PressTab(root);
        ClickTheButton(root);

        Assert.Equal(TimeMode.Continuous, root.World.TimeMode);
    }

    [Fact]
    public void Tab_DoesNothingInTheMenus()
    {
        (RootScreen root, _) = Create();
        foreach (Action open in new Action[] { root.OpenInventory, root.OpenSkillsScreen, root.OpenPauseMenu, root.OpenSaveGameScreen })
        {
            open();
            PressTab(root);
            Assert.Equal(TimeMode.Continuous, root.World.TimeMode);
            root.OpenMainScreen();
        }
    }

    [Fact]
    public void Button_Switches_AndTheMapKeepsTheKeyboard()
    {
        (RootScreen root, LocalGameSession session) = Create();

        ClickTheButton(root);

        Assert.Equal(TimeMode.TurnBased, root.World.TimeMode);
        Assert.True(root.MainScreen.IsFocused);

        ClickTheButton(root);
        GameScreens.Press(root, Keys.D);
        Tick(root, session);

        Assert.Equal(new Point(6, 5), HeroAt(root));
    }

    [Fact]
    public void Button_BehindThePauseMenu_DoesNothing()
    {
        (RootScreen root, _) = Create();
        root.OpenPauseMenu();

        ClickTheButton(root);

        Assert.Equal(TimeMode.Continuous, root.World.TimeMode);
    }

    [Fact]
    public void Tab_DoesNotWaitForTheEventsToBePresented()
    {
        (RootScreen root, _) = Create(TimeMode.TurnBased);
        EventBag eventBag = new EventBag();
        eventBag.AddEvent(new CharacterWalkedEvent(root.Session.Hero, HeroPosition, HeroPosition));
        root.EventPresentationEngine.AddEvents(eventBag);

        root.ProcessKeyboard(KeyboardInput.Press());
        root.ProcessKeyboard(KeyboardInput.Press(Keys.Tab));
        GameLoop.Settle(root);
        GameLoop.Settle(root);

        Assert.Equal(TimeMode.Continuous, root.World.TimeMode);
    }

    [Fact]
    public void AQueuedAction_IsShownUntilTheTick_AndPassingIsNot()
    {
        (RootScreen root, LocalGameSession session) = Create();

        GameScreens.Press(root, Keys.D);
        Assert.True(PanelShows(root, "Action queued"));
        Assert.Equal(HeroPosition, HeroAt(root));

        Tick(root, session);
        Assert.False(PanelShows(root, "Action queued"));
        Assert.Equal(new Point(6, 5), HeroAt(root));

        GameScreens.Press(root, Keys.Space);
        Assert.False(PanelShows(root, "Action queued"));
    }

    [Fact]
    public void Panel_InContinuousTime_HasNoTurns()
    {
        (RootScreen root, _, _) = CreateWithBo();

        Assert.True(PanelShows(root, "Continuous time"));
        Assert.False(PanelShows(root, "Your turn"));
        Assert.False(PanelShows(root, "Bo's turn"));
    }

    [Fact]
    public void Panel_SaysWhileTheGameWaits()
    {
        (RootScreen root, TestGameSession session, Hero bo) = CreateWithBo();

        session.AwayPlayers.Add(root.Session.Hero);
        session.RaisePlayerConnectionChanged(bo, false);

        Assert.True(PanelShows(root, "Waiting for players"));
    }

    [Fact]
    public void ATick_IsPresentedInTheFrameItArrives_SoKeysAreNotLost()
    {
        (RootScreen root, LocalGameSession session) = Create();
        GameScreens.Press(root, Keys.D);
        session.Tick();

        root.MainScreen.Update(Frame);

        Assert.False(root.EventPresentationEngine.IsPresenting);
        Assert.Equal(new Point(6, 5), root.MainScreen.MapScreen.GetInhabitantPosition(root.Session.Hero));
        root.ProcessKeyboard(KeyboardInput.Press(Keys.D));
        Assert.IsType<WalkAction>(session.QueuedAction);
    }

    [Fact]
    public void ADeadSpectator_SeesAWholeTickInOneFrame()
    {
        List<Citizen> citizens = Enumerable.Range(0, 6).Select(x => new Citizen(Guid.NewGuid(), $"Citizen {x}")).ToList();
        for (int i = 0; i < citizens.Count; i++)
        {
            _builder.WithInhabitant(citizens[i], new Point(10 + i, 10));
        }
        (RootScreen root, _, _) = CreateWithBo();
        EventBag death = new EventBag();
        root.Session.Hero.Die(root.World, death);
        GameScreens.Present(root, death);

        EventBag walks = new EventBag();
        for (int i = 0; i < citizens.Count; i++)
        {
            root.World.CurrentMap.MoveInhabitant(citizens[i], new Point(10 + i, 11));
            walks.AddEvent(new CharacterWalkedEvent(citizens[i], new Point(10 + i, 10), new Point(10 + i, 11)));
        }
        root.EventPresentationEngine.AddEvents(walks);

        root.MainScreen.Update(Frame);

        Assert.False(root.EventPresentationEngine.IsPresenting);
    }

    [Fact]
    public void Presenting_OnlyBlocksInputInTurnBasedTime()
    {
        foreach (TimeMode timeMode in Enum.GetValues<TimeMode>())
        {
            TestWorldBuilder builder = new TestWorldBuilder();
            World world = builder.Build();
            world.SetTimeMode(timeMode);
            RootScreen root = GameScreens.Create(world);
            EventBag eventBag = new EventBag();
            eventBag.AddEvent(new CharacterWalkedEvent(root.Session.Hero, HeroPosition, HeroPosition));
            root.EventPresentationEngine.AddEvents(eventBag);

            Assert.Equal(timeMode is TimeMode.TurnBased, root.IsInputBlocked);
            root.ProcessKeyboard(KeyboardInput.Press(Keys.D));
            Assert.Equal(timeMode is TimeMode.Continuous, root.Session.Hero.HasNextAction);
        }
    }

    [Fact]
    public void NotYourTurn_CannotAppearInContinuousTime()
    {
        (RootScreen root, TestGameSession session, _) = CreateWithBo();
        session.CanPlay = false;

        GameScreens.Press(root, Keys.D);

        Assert.DoesNotContain("It's not your turn", GameScreens.LogText(root));
    }

    [Fact]
    public void WhoLeaves_DoesNothing_InsteadOfPassingTurns()
    {
        (RootScreen root, TestGameSession session, Hero bo) = CreateWithBo();

        session.RaisePlayerConnectionChanged(bo, false);

        Assert.Contains("Bo left the game. Their character does nothing until they come back", GameScreens.LogText(root));
    }

    [Fact]
    public void AnotherPlayerSwitching_IsNamedInTheLog()
    {
        (RootScreen root, _, Hero bo) = CreateWithBo();
        EventBag eventBag = new EventBag();
        eventBag.AddEvent(new TimeModeChangedEvent(TimeMode.TurnBased, bo));

        GameScreens.Present(root, eventBag);

        Assert.Contains("Bo switched to turn-based time", GameScreens.LogText(root));
    }

    [Fact]
    public void AFailedTick_SaysTheGameChanged_WithoutNamingAnyone()
    {
        (RootScreen root, TestGameSession session, _) = CreateWithBo();

        session.FailTick();
        GameLoop.Settle(root);

        Assert.Equal(TimeMode.TurnBased, root.World.TimeMode);
        Assert.Contains("The game changed to turn-based time", GameScreens.LogText(root));
        Assert.DoesNotContain("You switched", GameScreens.LogText(root));
    }

    [Fact]
    public void BecomingTurnBased_IgnoresTheHeldKeys()
    {
        (RootScreen root, LocalGameSession session) = Create();
        try
        {
            KeyboardInput.Hold(TimeSpan.FromMilliseconds(16), Keys.D);
            session.SetTimeMode(TimeMode.TurnBased);
            GameLoop.Settle(root);
            for (int i = 0; i < 30; i++)
            {
                root.ProcessKeyboard(KeyboardInput.Hold(TimeSpan.FromMilliseconds(50), Keys.D));
                GameLoop.Settle(root);
            }

            Assert.Equal(HeroPosition, HeroAt(root));
        }
        finally
        {
            KeyboardInput.Hold(TimeSpan.Zero);
        }
    }

    [Fact]
    public void AChoiceThatOnlyChangesTheDialog_DoesNotWaitForTheTick()
    {
        Blacksmith blacksmith = new Blacksmith(Guid.NewGuid(), "Rickard");
        _builder.WithInhabitant(blacksmith, new Point(6, 5));
        (RootScreen root, _) = Create();
        GameScreens.Press(root, Keys.D);
        string home = ScreenText.All(root.MainScreen);
        int story = blacksmith.Conversation.HomePage.Choices.FindIndex(x => x is ChangePageConversationChoice);

        root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.D1 + story));

        Assert.False(root.Session.Hero.HasNextAction);
        Assert.NotEqual(home, ScreenText.All(root.MainScreen));
    }

    [Fact]
    public void Trade_OpensTheShopAtOnce()
    {
        Blacksmith blacksmith = new Blacksmith(Guid.NewGuid(), "Rickard");
        _builder.WithInhabitant(blacksmith, new Point(6, 5));
        (RootScreen root, _) = Create();
        GameScreens.Press(root, Keys.D);
        int trade = blacksmith.Conversation.HomePage.Choices.FindIndex(x => x is TradeConversationChoice);

        root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.D1 + trade));

        Assert.Same(root.BuyScreen, root.ActiveScreen);
        Assert.False(root.Session.Hero.HasNextAction);
    }

    [Theory]
    [InlineData("dialog")]
    [InlineData("loot")]
    [InlineData("buy")]
    [InlineData("sell")]
    [InlineData("deposit")]
    [InlineData("withdraw")]
    [InlineData("steal")]
    public void OpeningWhatTheHeroWouldWalkAwayFrom_CancelsAQueuedStep(string screen)
    {
        Blacksmith blacksmith = new Blacksmith(Guid.NewGuid(), "Rickard");
        _builder.WithInhabitant(blacksmith, new Point(6, 5));
        (RootScreen root, LocalGameSession session) = Create();
        BankVault vault = new BankVault(Guid.NewGuid());
        session.SubmitAction(new WalkAction(new Point(0, 1)));

        switch (screen)
        {
            case "dialog":
                root.MainScreen.SetState(new DialogState(root.MainScreen, root.World, root, blacksmith));
                break;
            case "loot":
                root.World.CurrentMap.AddItem(DemoItemFactory.Create(typeof(SparkWand)), HeroPosition, new EventBag());
                root.OpenLootScreen(HeroPosition);
                break;
            case "buy":
                root.OpenBuyScreen(blacksmith);
                break;
            case "sell":
                root.OpenSellScreen(blacksmith);
                break;
            case "deposit":
                root.OpenDepositScreen(vault);
                break;
            case "withdraw":
                root.OpenWithdrawScreen(vault);
                break;
            case "steal":
                root.OpenStealingScreen(blacksmith);
                break;
        }

        Assert.IsType<PassAction>(session.QueuedAction);
        Tick(root, session);
        Assert.Equal(HeroPosition, HeroAt(root));
    }

    [Fact]
    public void OpeningAScreen_KeepsOtherQueuedActions()
    {
        Blacksmith blacksmith = new Blacksmith(Guid.NewGuid(), "Rickard");
        _builder.WithInhabitant(blacksmith, new Point(6, 5));
        (RootScreen root, LocalGameSession session) = Create();
        session.SubmitAction(new MeleeAttackAction(new Point(6, 5), blacksmith));

        root.OpenBuyScreen(blacksmith);

        Assert.IsType<MeleeAttackAction>(session.QueuedAction);
    }

    [Fact]
    public void Panel_FollowsWhoIsUnderAStillMouse()
    {
        Citizen bob = new Citizen(Guid.NewGuid(), "Bob");
        _builder.WithInhabitant(bob, new Point(8, 8));
        (RootScreen root, _) = Create();
        root.MainScreen.SetState(new LookAtState(root.MainScreen, root.World, root));
        Point cell = root.MainScreen.MapScreen.WorldToScreenPosition(new Point(7, 8));
        MouseInput.MoveTo(MapSurface(root), cell);
        Assert.True(PanelShows(root, "No inhabitant in sight"));

        MoveAndPresent(root, bob, new Point(7, 8));

        Assert.True(PanelShows(root, "Bob"));
    }

    [Fact]
    public void Panel_FollowsTheItemCountUnderAStillMouse()
    {
        (RootScreen root, _) = Create();
        Point position = new Point(6, 5);
        MouseInput.MoveTo(MapSurface(root), root.MainScreen.MapScreen.WorldToScreenPosition(position));
        GameScreens.Press(root, Keys.LeftShift);
        Assert.False(PanelShows(root, "Dropped items:"));

        Item first = DemoItemFactory.Create(typeof(SparkWand));
        Item second = DemoItemFactory.Create(typeof(SparkWand));
        EventBag events = new EventBag();
        root.World.CurrentMap.AddItem(first, position, events);
        root.World.CurrentMap.AddItem(second, position, events);
        GameScreens.Present(root, events);
        Assert.True(PanelShows(root, "Dropped items: 2"));

        root.World.CurrentMap.RemoveItem(first, position, new EventBag());
        root.MainScreen.UpdateUI();

        Assert.True(PanelShows(root, "Dropped items: 1"));

        events = new EventBag();
        root.World.CurrentMap.RemoveItem(second, position, events);
        GameScreens.Present(root, events);

        Assert.False(PanelShows(root, "Dropped items:"));
    }

    private static MainScreenState CreateTargetingState(RootScreen root, Type type)
    {
        if (type == typeof(TileTargetAbilityState))
            return new TileTargetAbilityState(root.MainScreen, root.World, root, new SparkAbility());
        if (type == typeof(TileTargetItemState))
        {
            SparkWand wand = (SparkWand)DemoItemFactory.Create(typeof(SparkWand));
            root.Session.Hero.AddItem(wand);
            return new TileTargetItemState(root.MainScreen, root.World, root, wand);
        }

        return (MainScreenState)Activator.CreateInstance(type, root.MainScreen, root.World, root);
    }

    [Theory]
    [InlineData(typeof(AttackState))]
    [InlineData(typeof(StealingState))]
    [InlineData(typeof(TileTargetAbilityState))]
    [InlineData(typeof(TileTargetItemState))]
    public void AClickOnWhoJustSteppedIn_IsRefused_UntilAMomentPasses(Type stateType)
    {
        Citizen bob = new Citizen(Guid.NewGuid(), "Bob");
        _builder.WithInhabitant(bob, new Point(7, 5));
        (RootScreen root, _) = Create();
        MainScreenState state = CreateTargetingState(root, stateType);
        root.MainScreen.SetState(state);
        Point target = new Point(6, 5);
        MoveAndPresent(root, bob, target);

        state.OnTileClicked(target);

        Assert.Same(state, root.MainScreen.State);
        Assert.Same(root.MainScreen, root.ActiveScreen);
        Assert.False(root.Session.Hero.HasNextAction);
        Assert.Contains("The target moved", GameScreens.LogText(root));

        root.MainScreen.MapScreen.Update(TimeSpan.FromMilliseconds(210));
        state.OnTileClicked(target);

        Assert.NotSame(state, root.MainScreen.State);
        if (stateType == typeof(StealingState))
            Assert.Same(root.StealingScreen, root.ActiveScreen);
        else
            Assert.True(root.Session.Hero.HasNextAction);
    }

    [Fact]
    public void JustSteppedIn_GoesByTheCellOfTheScreen_AsTheCameraMovesToo()
    {
        Citizen bob = new Citizen(Guid.NewGuid(), "Bob");
        //Far enough from the borders for the camera to follow the hero.
        _builder.WithHeroAt(new Point(100, 30)).WithInhabitant(bob, new Point(102, 30));
        (RootScreen root, LocalGameSession session) = Create();
        Point cell = root.MainScreen.MapScreen.WorldToScreenPosition(new Point(102, 30));

        GameScreens.Press(root, Keys.D);
        Tick(root, session);

        Point bobAt = root.World.CurrentMap.GetInhabitantPosition(bob);
        Assert.Equal(new Point(101, 30), HeroAt(root));
        if (bobAt == new Point(102, 30))
            Assert.NotEqual(cell, root.MainScreen.MapScreen.WorldToScreenPosition(bobAt));
        Assert.True(root.MainScreen.MapScreen.OccupantJustChanged(bobAt));
    }

    [Fact]
    public void JustSteppedIn_InTurnBasedTime_IsNotRefused()
    {
        Citizen bob = new Citizen(Guid.NewGuid(), "Bob");
        _builder.WithInhabitant(bob, new Point(7, 5));
        (RootScreen root, _) = Create(TimeMode.TurnBased);
        AttackState state = new AttackState(root.MainScreen, root.World, root);
        root.MainScreen.SetState(state);
        MoveAndPresent(root, bob, new Point(6, 5));

        state.OnTileClicked(new Point(6, 5));

        Assert.True(root.Session.Hero.HasNextAction);
    }

    [Fact]
    public void MovingTheMouseOntoSomeone_IsNotAChange()
    {
        Citizen bob = new Citizen(Guid.NewGuid(), "Bob");
        _builder.WithInhabitant(bob, new Point(6, 5));
        (RootScreen root, _) = Create();

        MouseInput.MoveTo(MapSurface(root), root.MainScreen.MapScreen.WorldToScreenPosition(new Point(6, 5)));

        Assert.False(root.MainScreen.MapScreen.OccupantJustChanged(new Point(6, 5)));
    }

    [Fact]
    public void Zooming_ForgetsTheMouseAndTheChangesOfTheOldCells()
    {
        Citizen bob = new Citizen(Guid.NewGuid(), "Bob");
        _builder.WithInhabitant(bob, new Point(8, 8));
        (RootScreen root, _) = Create();
        MouseInput.MoveTo(MapSurface(root), root.MainScreen.MapScreen.WorldToScreenPosition(new Point(8, 8)));

        GameScreens.Press(root, Keys.OemPlus);

        //The cells are as big as the zoom: nobody stepped in, and where the mouse is isn't known until it moves.
        Assert.Null(root.MainScreen.MapScreen.HoveredPosition);
        Assert.False(root.MainScreen.MapScreen.OccupantJustChanged(new Point(8, 8)));
    }
}
