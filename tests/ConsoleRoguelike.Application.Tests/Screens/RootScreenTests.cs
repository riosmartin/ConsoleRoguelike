using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Networking.Connections;
using ConsoleRoguelike.Application.Screens.Main.States;
using ConsoleRoguelike.Application.Screens.Skills;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Items.Instances.Potions;
using ConsoleRoguelike.Demo.Items.Instances.Wands;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Creation;
using ConsoleRoguelike.Multiplayer.Server;
using ConsoleRoguelike.Networking.Server;
using ConsoleRoguelike.Shared.Logging;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Screens;

[Collection(SadConsoleCollection.Name)]
public class RootScreenTests
{
    private readonly TestWorldBuilder _builder = new TestWorldBuilder();

    private IEnumerable<TopLevelScreen> AllScreens(RootScreen root)
    {
        return new TopLevelScreen[] { root.MainScreen, root.InventoryScreen, root.LootScreen, root.StealingScreen, root.BuyScreen, root.SellScreen, root.SkillsScreen, root.InventoryItemTargetScreen, root.InventoryAbilityItemTargetScreen, root.GameOverScreen };
    }

    private void AssertOnlyActive(RootScreen root, TopLevelScreen expected)
    {
        Assert.Same(expected, root.ActiveScreen);
        Assert.All(AllScreens(root), x => Assert.Equal(ReferenceEquals(x, expected), x.IsVisible));
    }

    [Fact]
    public void Constructor_ShowsOnlyTheMainScreenInDefaultState()
    {
        RootScreen root = GameScreens.Create(_builder.Build());

        AssertOnlyActive(root, root.MainScreen);
        Assert.IsType<DefaultState>(root.MainScreen.State);
        Assert.Same(root.World, root.Session.World);
        Assert.Equal(new Point(160, 45), RootScreen.ScreenSize);
    }

    [Fact]
    public void OpenInventory_ShowsTheInventoryScreen()
    {
        RootScreen root = GameScreens.Create(_builder.Build());

        root.OpenInventory();

        AssertOnlyActive(root, root.InventoryScreen);
    }

    [Fact]
    public void OpenSkillsScreen_ShowsTheSkillsScreen()
    {
        RootScreen root = GameScreens.Create(_builder.Build());

        root.OpenSkillsScreen();

        AssertOnlyActive(root, root.SkillsScreen);
    }

    [Fact]
    public void OpenBuyAndSellScreens_ShowThemForTheTrader()
    {
        Blacksmith blacksmith = new Blacksmith(Guid.NewGuid(), "Rickard");
        RootScreen root = GameScreens.Create(_builder.WithInhabitant(blacksmith, new Point(8, 8)).Build());

        root.OpenBuyScreen(blacksmith);
        AssertOnlyActive(root, root.BuyScreen);

        root.OpenSellScreen(blacksmith);
        AssertOnlyActive(root, root.SellScreen);
    }

    [Fact]
    public void OpenLootScreen_ShowsTheLootScreen()
    {
        World world = _builder.Build();
        world.CurrentMap.AddItem(DemoItemFactory.Create(typeof(Apple)), new Point(5, 5), new EventBag());
        RootScreen root = GameScreens.Create(world);

        root.OpenLootScreen(new Point(5, 5));

        AssertOnlyActive(root, root.LootScreen);
    }

    [Fact]
    public void Escape_OnEverySecondaryScreen_ReturnsToTheMainScreen()
    {
        Blacksmith blacksmith = new Blacksmith(Guid.NewGuid(), "Rickard");
        World world = _builder.WithInhabitant(blacksmith, new Point(5, 6)).Build();
        world.CurrentMap.AddItem(DemoItemFactory.Create(typeof(Apple)), new Point(5, 5), new EventBag());
        RootScreen root = GameScreens.Create(world);
        List<Action> openers = new List<Action>
        {
            root.OpenInventory,
            root.OpenSkillsScreen,
            () => root.OpenLootScreen(new Point(5, 5)),
            () => root.OpenBuyScreen(blacksmith),
            () => root.OpenSellScreen(blacksmith),
            () => { root.StealingScreen.SetTarget(blacksmith); root.SetActiveScreen(root.StealingScreen); },
            () => { root.InventoryAbilityItemTargetScreen.SetOwner(world.Players[0], new ConsoleRoguelike.Demo.Skills.Abilities.BlackMagic.RottingFeastAbility()); root.SetActiveScreen(root.InventoryAbilityItemTargetScreen); },
        };

        foreach (Action open in openers)
        {
            open();
            Assert.NotSame(root.MainScreen, root.ActiveScreen);

            root.ProcessKeyboard(KeyboardInput.Press(Keys.Escape));

            AssertOnlyActive(root, root.MainScreen);
        }
    }

    [Fact]
    public void InvalidHeroAction_IsReportedInTheLog()
    {
        RootScreen root = GameScreens.Create(_builder.WithTile(new Point(6, 5), Tile.StoneWall).Build());

        GameScreens.Press(root, Keys.D);

        Assert.Contains("You can't go there", GameScreens.LogText(root));
    }

    [Fact]
    public void UsingAWandFromTheInventory_SwitchesToTileTargeting()
    {
        SparkWand wand = (SparkWand)DemoItemFactory.Create(typeof(SparkWand));
        World world = _builder.Build();
        world.Players[0].AddItem(wand);
        RootScreen root = GameScreens.Create(world);
        root.OpenInventory();
        root.InventoryScreen.OnSelectedItemsUpdated(new List<ConsoleRoguelike.Application.Screens.Inventories.ItemLists.ItemStack>(), new List<Item> { wand });

        root.ProcessKeyboard(KeyboardInput.Press(Keys.F));

        AssertOnlyActive(root, root.MainScreen);
        Assert.IsType<TileTargetItemState>(root.MainScreen.State);
    }

    private static SkillsListScreen OpenSkillsAndExpand(RootScreen root, int skillRow)
    {
        root.OpenSkillsScreen();
        SkillsListScreen list = root.SkillsScreen.ContainedScreen.Children.OfType<SkillsListScreen>().Single();
        ListSurfaces.ToggleRow(list, skillRow);
        return list;
    }

    [Fact]
    public void CastingATileTargetAbility_SwitchesToTileTargeting()
    {
        RootScreen root = GameScreens.Create(_builder.Build());
        root.Session.Hero.AlterBonusSkill(CharacterSkill.RedMagic, 1, new EventBag());
        root.Session.Hero.AlterResourceCurrentValue(CharacterResource.RedMana, 1, new EventBag());
        SkillsListScreen list = OpenSkillsAndExpand(root, 0);
        ListSurfaces.ClickRow(list, 1);

        root.ProcessKeyboard(KeyboardInput.Press(Keys.F));

        AssertOnlyActive(root, root.MainScreen);
        Assert.IsType<TileTargetAbilityState>(root.MainScreen.State);
    }

    [Fact]
    public void CastingASelfTargetAbility_QueuesTheCast()
    {
        World world = _builder.Build();
        RootScreen root = GameScreens.Create(world);
        root.Session.Hero.AlterBonusSkill(CharacterSkill.GreenMagic, 1, new EventBag());
        root.Session.Hero.AlterResourceCurrentValue(CharacterResource.GreenMana, 1, new EventBag());
        SkillsListScreen list = OpenSkillsAndExpand(root, 2);
        ListSurfaces.ClickRow(list, 3);

        root.ProcessKeyboard(KeyboardInput.Press(Keys.F));

        AssertOnlyActive(root, root.MainScreen);
        CastSelfTargetAbilityAction cast = Assert.IsType<CastSelfTargetAbilityAction>(world.Players[0].GetAction(world));
        Assert.IsType<ConsoleRoguelike.Demo.Skills.Abilities.GreenMagic.BerrycraftAbility>(cast.Ability);
    }

    [Fact]
    public void CastingAnItemTargetAbility_OpensTheItemTargetScreenThenQueuesTheCast()
    {
        Apple apple = (Apple)DemoItemFactory.Create(typeof(Apple));
        World world = _builder.Build();
        world.Players[0].AddItem(apple);
        RootScreen root = GameScreens.Create(world);
        root.Session.Hero.AlterBonusSkill(CharacterSkill.BlackMagic, 1, new EventBag());
        root.Session.Hero.AlterResourceCurrentValue(CharacterResource.BlackMana, 1, new EventBag());
        SkillsListScreen list = OpenSkillsAndExpand(root, 3);
        ListSurfaces.ClickRow(list, 4);

        root.ProcessKeyboard(KeyboardInput.Press(Keys.F));
        AssertOnlyActive(root, root.InventoryAbilityItemTargetScreen);

        root.InventoryAbilityItemTargetScreen.OnSelectedItemsUpdated(new List<ConsoleRoguelike.Application.Screens.Inventories.ItemLists.ItemStack>(), new List<Item> { apple });
        root.ProcessKeyboard(KeyboardInput.Press(Keys.F));

        AssertOnlyActive(root, root.MainScreen);
        CastItemTargetAbilityAction cast = Assert.IsType<CastItemTargetAbilityAction>(world.Players[0].GetAction(world));
        Assert.Same(apple, cast.TargetItem);
    }

    private static (TestGameSession Session, Hero Bo) TwoPlayers(TestWorldBuilder builder)
    {
        Hero bo = new Hero(Guid.NewGuid(), "Bo", 100);
        return (new TestGameSession(builder.WithPlayer(bo, new Point(7, 5)).Build()), bo);
    }

    [Fact]
    public void ActionOutsideTheTurn_IsRefusedWithAMessage()
    {
        (TestGameSession session, Hero _) = TwoPlayers(_builder);
        RootScreen root = GameScreens.Create(session);
        session.CanPlay = false;

        GameScreens.Press(root, Keys.D);

        Assert.Contains("It's not your turn", GameScreens.LogText(root));
        Assert.Equal(new Point(5, 5), root.World.CurrentMap.GetInhabitantPosition(root.Session.Hero));
    }

    [Fact]
    public void PlayerLeavingAndComingBack_IsLogged()
    {
        (TestGameSession session, Hero bo) = TwoPlayers(_builder);
        RootScreen root = GameScreens.Create(session);

        session.RaisePlayerConnectionChanged(bo, false);
        Assert.Contains("Bo left the game. Their character passes its turns until they come back", GameScreens.LogText(root));

        session.RaisePlayerConnectionChanged(bo, true);
        Assert.Contains("Bo is back", GameScreens.LogText(root));
    }

    [Fact]
    public void SessionDisconnectedAndWorldReplaced_AreSignaled()
    {
        (TestGameSession session, Hero _) = TwoPlayers(_builder);
        RootScreen root = GameScreens.Create(session, PlayerRole.Guest);
        ConnectionClosure closure = new ConnectionClosure(CloseReason.ClosedByPeer, "The host left");
        List<ConnectionClosure> closures = new List<ConnectionClosure>();
        int replacements = 0;
        root.OnDisconnectedSignal += closures.Add;
        root.OnWorldReplacedSignal += () => replacements++;

        session.RaiseDisconnected(closure);
        session.RaiseWorldReplaced();

        Assert.Same(closure, Assert.Single(closures));
        Assert.Equal(1, replacements);
    }

    [Fact]
    public void DetachFromSession_StopsListeningToIt()
    {
        (TestGameSession session, Hero bo) = TwoPlayers(_builder);
        RootScreen root = GameScreens.Create(session, PlayerRole.Guest);
        int signals = 0;
        root.OnDisconnectedSignal += _ => signals++;
        root.OnWorldReplacedSignal += () => signals++;

        root.DetachFromSession();
        session.RaiseDisconnected(new ConnectionClosure(CloseReason.ClosedByPeer, "The host left"));
        session.RaiseWorldReplaced();
        session.RaisePlayerConnectionChanged(bo, false);

        Assert.Equal(0, signals);
        Assert.DoesNotContain("Bo left", GameScreens.LogText(root));
    }

    [Theory]
    [InlineData(PlayerRole.Host)]
    [InlineData(PlayerRole.Guest)]
    public void GameOver_WithOthers_GoesBackToTheLobby(PlayerRole role)
    {
        (TestGameSession session, Hero _) = TwoPlayers(_builder);
        RootScreen root = GameScreens.Create(session, role);

        root.OpenGameOverScreen();

        Assert.Contains("Your party has died", ScreenText.All(root.GameOverScreen));
        Assert.Contains("[Enter] Back to the lobby", ScreenText.All(root.GameOverScreen));
    }

    [Fact]
    public void PauseMenu_ResumesAndLeaves()
    {
        RootScreen root = GameScreens.Create(_builder.Build());
        int leaves = 0;
        root.OnLeaveSignal += () => leaves++;

        root.OpenPauseMenu();
        Assert.Same(root.PauseMenuScreen, root.ActiveScreen);
        root.ProcessKeyboard(KeyboardInput.Press(Keys.Escape));
        Assert.Same(root.MainScreen, root.ActiveScreen);

        root.OpenPauseMenu();
        root.ProcessKeyboard(KeyboardInput.Press(Keys.L));
        root.ProcessKeyboard(KeyboardInput.Press(Keys.Y));
        Assert.Equal(1, leaves);
    }

    [Fact]
    public void LootScreen_WhenSomeoneElseTakesThePile_Closes()
    {
        World world = _builder.Build();
        Item apple = DemoItemFactory.Create(typeof(Apple));
        world.CurrentMap.AddItem(apple, new Point(5, 6), new EventBag());
        world.CurrentMap.AddItem(DemoItemFactory.Create(typeof(Apple)), new Point(5, 6), new EventBag());
        RootScreen root = GameScreens.Create(world);
        root.OpenLootScreen(new Point(5, 6));

        world.CurrentMap.RemoveItem(apple, new Point(5, 6), new EventBag());
        root.MainScreen.UpdateUI();
        Assert.Same(root.LootScreen, root.ActiveScreen);

        world.CurrentMap.RemoveItem(world.CurrentMap.GetItemContainerAt(new Point(5, 6)).Items[0], new Point(5, 6), new EventBag());
        root.MainScreen.UpdateUI();
        Assert.Same(root.MainScreen, root.ActiveScreen);
    }

    [Fact]
    public void BuyScreen_WhenTheTraderLeaves_Closes()
    {
        Blacksmith blacksmith = new Blacksmith(Guid.NewGuid(), "Rickard");
        World world = _builder.WithInhabitant(blacksmith, new Point(8, 8)).Build();
        RootScreen root = GameScreens.Create(world);
        root.OpenBuyScreen(blacksmith);

        world.CurrentMap.RemoveInhabitant(blacksmith);
        root.MainScreen.UpdateUI();

        Assert.Same(root.MainScreen, root.ActiveScreen);
    }

    [Fact]
    public void Inventory_StaysOpenAfterUpdates_UntilTheHeroDies()
    {
        World world = _builder.Build();
        RootScreen root = GameScreens.Create(world);
        root.OpenInventory();

        root.MainScreen.UpdateUI();
        Assert.Same(root.InventoryScreen, root.ActiveScreen);

        world.CurrentMap.RemoveInhabitant(root.Session.Hero);
        root.MainScreen.UpdateUI();
        Assert.Same(root.MainScreen, root.ActiveScreen);
    }

    [Fact]
    public async Task JoinRequestsPanel_ShowsOnTheMapOnlyWhileSomeoneAsks()
    {
        HostJoinRequests requests = new HostJoinRequests(new BanList());
        RootScreen root = GameScreens.Create(TwoPlayers(_builder).Session, PlayerRole.Host, requests);
        root.Update(TimeSpan.FromMilliseconds(16));
        Assert.False(root.JoinRequestsScreen.IsVisible);

        Task<JoinDecision> decision = requests.DecideAsync(new JoinRequest("Bo", "192.168.1.20"), CancellationToken.None);
        root.Update(TimeSpan.FromMilliseconds(16));
        Assert.True(root.JoinRequestsScreen.IsVisible);
        Assert.Contains("Bo (192.168.1.20)", ScreenText.All(root.JoinRequestsScreen));

        root.OpenInventory();
        root.Update(TimeSpan.FromMilliseconds(16));
        Assert.False(root.JoinRequestsScreen.IsVisible);

        root.OpenMainScreen();
        root.ProcessKeyboard(KeyboardInput.Press(Keys.F1));
        root.Update(TimeSpan.FromMilliseconds(16));
        Assert.True(decision.IsCompletedSuccessfully);
        Assert.True((await decision).Accepted);
        Assert.False(root.JoinRequestsScreen.IsVisible);
    }

    [Fact]
    public void JoinRequestsPanel_IsOnlyTheHosts()
    {
        Assert.Null(GameScreens.Create(TwoPlayers(_builder).Session, PlayerRole.Guest).JoinRequestsScreen);
    }

    [Fact]
    public void SaveFromThePauseMenu_OpensTheSaveScreenOverTheMap_AndSignalsTheName()
    {
        RootScreen root = GameScreens.Create(_builder.Build());
        List<string> saves = new List<string>();
        root.OnSaveSignal += saves.Add;

        root.OpenPauseMenu();
        root.ProcessKeyboard(KeyboardInput.Press(Keys.S));
        Assert.Same(root.SaveGameScreen, root.ActiveScreen);
        Assert.True(root.MainScreen.IsVisible);

        root.SaveGameScreen.NameField.Text = "Camp";
        root.ProcessKeyboard(KeyboardInput.Press(Keys.Enter));
        Assert.Equal(new[] { "Camp" }, saves);
        Assert.Equal("Saving...", root.SaveGameScreen.Status);

        root.ProcessKeyboard(KeyboardInput.Press(Keys.Escape));
        Assert.Same(root.PauseMenuScreen, root.ActiveScreen);
    }

    //The game sends the keys to the focused object, not to the RootScreen.
    private static void PressOnTheFocusedScreen(Keys key)
    {
        GameHost.Instance.FocusedScreenObjects.ScreenObject.ProcessKeyboard(KeyboardInput.Press(key));
    }

    [Fact]
    public void SaveScreen_AfterClickingTheNameField_StillTakesEnterAndEscape()
    {
        RootScreen root = GameScreens.Create(_builder.Build());
        List<string> saves = new List<string>();
        root.OnSaveSignal += saves.Add;
        root.OpenSaveGameScreen();

        MouseInput.Click(root.SaveGameScreen.ContainedScreen, root.SaveGameScreen.NameField.Position + new Point(1, 0));
        Assert.Same(root.SaveGameScreen, GameHost.Instance.FocusedScreenObjects.ScreenObject);
        root.SaveGameScreen.NameField.Text = "Camp";
        PressOnTheFocusedScreen(Keys.Enter);
        Assert.Equal(new[] { "Camp" }, saves);

        PressOnTheFocusedScreen(Keys.Escape);
        Assert.Same(root.PauseMenuScreen, root.ActiveScreen);
    }

    [Fact]
    public void ClickingTheMap_KeepsTheKeysOnTheMainScreen()
    {
        RootScreen root = GameScreens.Create(_builder.Build());
        root.OpenMainScreen();
        IScreenSurface tiles = (IScreenSurface)root.MainScreen.MapScreen.ContainedScreen.Children[0];

        MouseInput.Click(tiles, new Point(3, 3));

        Assert.Same(root.MainScreen, GameHost.Instance.FocusedScreenObjects.ScreenObject);
    }

    private static async Task<RootScreen> PlayWithAsync(OnlineGame game, Type itemType)
    {
        await game.JoinAsync(OnlineGame.SinglePlayerName);
        Polling.Until(() => game.Client.Lobby?.CatalogSeed is not null, () => game.Client.Update(new EventBag()), "the shop");
        CharacterDraft draft = StarterCharacters.CreateDraft(new WorldGenerator().CreateWorldProperties(), game.Client.Lobby.CatalogSeed.Value, game.PlayerName);
        Assert.True(draft.TryTrade(new[] { draft.InStock.First(x => x.Item.GetType() == itemType && x.Item.Enchantment is null).Id }, true));
        await StartOnlineGame.PlayAsync(game, draft.CaptureBuild());

        RootScreen root = GameScreens.Create(game.GetSession());
        Polling.Until(() => root.Session.IsMyTurn, () => GameLoop.Settle(root), "the hero's turn");
        return root;
    }

    [Fact]
    public async Task SinglePlayerServer_AUsedPotion_CannotBeUsedAgain()
    {
        await using OnlineGame game = OnlineGame.CreateSinglePlayer(new NullLogger(), startingTimeMode: TimeMode.TurnBased);
        RootScreen root = await PlayWithAsync(game, typeof(RedPotion));
        GameScreens.Press(root, Keys.I);
        root.ProcessKeyboard(KeyboardInput.Press(Keys.S));
        root.ProcessKeyboard(KeyboardInput.Press(Keys.F));
        Polling.Until(() => root.Session.IsMyTurn && !root.Session.Hero.GetItems().OfType<RedPotion>().Any(), () => GameLoop.Settle(root), "the potion to be used");

        root.OpenInventory();
        root.ProcessKeyboard(KeyboardInput.Press(Keys.F));

        Assert.Same(root.InventoryScreen, root.ActiveScreen);
        Assert.True(root.Session.IsMyTurn);
        Assert.Single(root.Session.Hero.GetItems().OfType<EmptyFlask>());
    }

    [Fact]
    public async Task SinglePlayerServer_AnUpdate_KeepsTargetingWithAnItemStillOwned()
    {
        await using OnlineGame game = OnlineGame.CreateSinglePlayer(new NullLogger(), startingTimeMode: TimeMode.TurnBased);
        RootScreen root = await PlayWithAsync(game, typeof(SparkWand));
        GameScreens.Press(root, Keys.I);
        root.ProcessKeyboard(KeyboardInput.Press(Keys.S));
        root.ProcessKeyboard(KeyboardInput.Press(Keys.F));
        int round = root.World.CurrentRound;

        root.Session.SubmitAction(new PassAction());
        Polling.Until(() => root.World.CurrentRound > round && root.Session.IsMyTurn, () => GameLoop.Settle(root), "the update");

        Assert.IsType<TileTargetItemState>(root.MainScreen.State);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ShopScreens_WhenThePartyBecomesWanted_CloseTellingWhy(bool buying)
    {
        Blacksmith blacksmith = new Blacksmith(Guid.NewGuid(), "Rickard");
        World world = _builder.WithInhabitant(blacksmith, new Point(8, 8)).Build();
        RootScreen root = GameScreens.Create(world);
        if (buying)
            root.OpenBuyScreen(blacksmith);
        else
            root.OpenSellScreen(blacksmith);

        world.SetFactionHostility(CharacterFaction.Citizen, CharacterFaction.Player, new EventBag());
        root.OnWorldUpdated();

        Assert.Same(root.MainScreen, root.ActiveScreen);
        Assert.Contains("Blacksmith Rickard doesn't want to trade with you", GameScreens.LogText(root));
    }

    [Fact]
    public void OpenBuyScreen_WhenThePartyIsWanted_DoesNotOpen()
    {
        Blacksmith blacksmith = new Blacksmith(Guid.NewGuid(), "Rickard");
        World world = _builder.WithInhabitant(blacksmith, new Point(8, 8)).Build();
        RootScreen root = GameScreens.Create(world);
        world.SetFactionHostility(CharacterFaction.Citizen, CharacterFaction.Player, new EventBag());

        root.OpenBuyScreen(blacksmith);

        Assert.Same(root.MainScreen, root.ActiveScreen);
    }

    private static TileMap CreateOtherMap()
    {
        Tile[,] tiles = new Tile[20, 20];
        for (int x = 0; x < 20; x++)
        {
            for (int y = 0; y < 20; y++)
            {
                tiles[x, y] = Tile.StoneFloor;
            }
        }
        return new TileMap(tiles);
    }

    private static void Travel(RootScreen root, PlayerCharacter traveller)
    {
        TileMap previousMap = root.World.CurrentMap;
        TileMap destination = CreateOtherMap();
        EventBag eventBag = new EventBag();
        Point arrival = root.World.ChangeMap(destination, new Point(10, 10), traveller);
        eventBag.AddEvent(new CharacterChangedMapEvent(traveller, previousMap, destination, arrival));
        GameScreens.Present(root, eventBag);
    }

    private static MainScreenState CreateState(RootScreen root, Type type)
    {
        if (type == typeof(TileTargetAbilityState))
            return new TileTargetAbilityState(root.MainScreen, root.World, root, new ConsoleRoguelike.Demo.Skills.Abilities.RedMagic.SparkAbility());
        if (type == typeof(TileTargetItemState))
        {
            SparkWand wand = (SparkWand)DemoItemFactory.Create(typeof(SparkWand));
            root.Session.Hero.AddItem(wand);
            return new TileTargetItemState(root.MainScreen, root.World, root, wand);
        }
        if (type == typeof(DialogState))
            return new DialogState(root.MainScreen, root.World, root, root.World.CurrentMap.Inhabitants.Values.Select(x => x.Object).OfType<Blacksmith>().Single());

        return (MainScreenState)Activator.CreateInstance(type, root.MainScreen, root.World, root);
    }

    [Theory]
    [InlineData(typeof(LookAtState))]
    [InlineData(typeof(AttackState))]
    [InlineData(typeof(StealingState))]
    [InlineData(typeof(TileTargetAbilityState))]
    [InlineData(typeof(TileTargetItemState))]
    [InlineData(typeof(DialogState))]
    public void HeroKilled_WhileTargetingOrTalking_EndsIt(Type stateType)
    {
        _builder.WithInhabitant(new Blacksmith(Guid.NewGuid(), "Rickard"), new Point(5, 6));
        RootScreen root = GameScreens.Create(TwoPlayers(_builder).Session);
        root.MainScreen.SetState(CreateState(root, stateType));
        EventBag eventBag = new EventBag();

        root.Session.Hero.Die(root.World, eventBag);
        GameScreens.Present(root, eventBag);

        Assert.IsType<DefaultState>(root.MainScreen.State);
        root.MainScreen.OnTileClicked(new Point(7, 5));
        Assert.Empty(root.MainScreen.MapScreen.ContainedScreen.Children.OfType<AnimatedScreenObject>());
        Assert.DoesNotContain(root.MainScreen.MapScreen.ContainedScreen.Children.OfType<ScreenSurface>(), surface => surface.Width == 1 && surface.Height == 1);
        Assert.Same(root.MainScreen, root.ActiveScreen);
    }

    [Theory]
    [InlineData(typeof(LookAtState), false)]
    [InlineData(typeof(AttackState), false)]
    [InlineData(typeof(StealingState), false)]
    [InlineData(typeof(TileTargetAbilityState), false)]
    [InlineData(typeof(TileTargetItemState), false)]
    [InlineData(typeof(AttackState), true)]
    public void PartyTravels_WhileTargeting_EndsItAndShowsTheHero(Type stateType, bool underTheInventory)
    {
        Blacksmith leftBehind = new Blacksmith(Guid.NewGuid(), "Rickard");
        _builder.WithInhabitant(leftBehind, new Point(5, 6));
        (TestGameSession session, Hero bo) = TwoPlayers(_builder);
        RootScreen root = GameScreens.Create(session);
        root.MainScreen.SetState(CreateState(root, stateType));
        root.MainScreen.InhabitantInfoScreen.SetInhabitant(leftBehind);
        if (underTheInventory)
            root.OpenInventory();

        Travel(root, bo);

        Assert.IsType<DefaultState>(root.MainScreen.State);
        Assert.Empty(root.MainScreen.MapScreen.ContainedScreen.Children.OfType<AnimatedScreenObject>());
        Assert.DoesNotContain(root.MainScreen.MapScreen.ContainedScreen.Children.OfType<ScreenSurface>(), surface => surface.Width == 1 && surface.Height == 1);
        Assert.DoesNotContain("Rickard", ScreenText.All(root.MainScreen.InhabitantInfoScreen));
    }

    [Fact]
    public void PartyTravels_WhileStealingFromAnAlly_ClosesTheStealingScreen()
    {
        (TestGameSession session, Hero bo) = TwoPlayers(_builder);
        RootScreen root = GameScreens.Create(session);
        root.StealingScreen.SetTarget(bo);
        root.SetActiveScreen(root.StealingScreen);

        Travel(root, bo);

        Assert.Same(root.MainScreen, root.ActiveScreen);
    }

    private static void HoldForTwoSeconds(RootScreen root, Keys key)
    {
        for (int i = 0; i < 20; i++)
        {
            root.ProcessKeyboard(KeyboardInput.Hold(TimeSpan.FromMilliseconds(100), key));
            GameLoop.Settle(root);
        }
    }

    private static void ReleaseAndPress(RootScreen root, Keys key)
    {
        root.ProcessKeyboard(KeyboardInput.Hold(TimeSpan.FromMilliseconds(16)));
        root.ProcessKeyboard(KeyboardInput.Hold(TimeSpan.FromMilliseconds(16), key));
        GameLoop.Settle(root);
        KeyboardInput.Hold(TimeSpan.FromMilliseconds(16));
    }

    [Fact]
    public void ScreenClosedByTheWorld_IgnoresTheKeysHeldUntilTheyAreReleased()
    {
        Blacksmith blacksmith = new Blacksmith(Guid.NewGuid(), "Rickard");
        World world = _builder.WithInhabitant(blacksmith, new Point(8, 8)).Build();
        RootScreen root = GameScreens.Create(world);
        root.OpenBuyScreen(blacksmith);
        root.ProcessKeyboard(KeyboardInput.Hold(TimeSpan.FromMilliseconds(16), Keys.S));

        world.SetFactionHostility(CharacterFaction.Citizen, CharacterFaction.Player, new EventBag());
        root.OnWorldUpdated();
        HoldForTwoSeconds(root, Keys.S);
        Assert.Equal(new Point(5, 5), world.CurrentMap.GetInhabitantPosition(root.Session.Hero));

        ReleaseAndPress(root, Keys.S);
        Assert.Equal(new Point(5, 6), world.CurrentMap.GetInhabitantPosition(root.Session.Hero));
    }

    [Fact]
    public void ConversationClosedByTheWorld_IgnoresTheKeysHeldUntilTheyAreReleased()
    {
        Blacksmith blacksmith = new Blacksmith(Guid.NewGuid(), "Rickard");
        World world = _builder.WithInhabitant(blacksmith, new Point(6, 5)).Build();
        RootScreen root = GameScreens.Create(world);
        root.ProcessKeyboard(KeyboardInput.Hold(TimeSpan.FromMilliseconds(16), Keys.D));
        Assert.IsType<DialogState>(root.MainScreen.State);
        EventBag eventBag = new EventBag();

        blacksmith.Die(world, eventBag);
        GameScreens.Present(root, eventBag);
        HoldForTwoSeconds(root, Keys.D);
        Assert.Equal(new Point(5, 5), world.CurrentMap.GetInhabitantPosition(root.Session.Hero));

        ReleaseAndPress(root, Keys.D);
        Assert.Equal(new Point(6, 5), world.CurrentMap.GetInhabitantPosition(root.Session.Hero));
    }

    [Fact]
    public void TakenAlongByATraveller_IgnoresTheKeysHeldUntilTheyAreReleased()
    {
        (TestGameSession session, Hero bo) = TwoPlayers(_builder);
        RootScreen root = GameScreens.Create(session);
        KeyboardInput.Hold(TimeSpan.FromMilliseconds(16), Keys.D);

        Travel(root, bo);
        bo.SetNextAction(new PassAction());
        GameLoop.Settle(root);
        Point arrival = root.World.CurrentMap.GetInhabitantPosition(session.Hero);
        HoldForTwoSeconds(root, Keys.D);
        Assert.Equal(arrival, root.World.CurrentMap.GetInhabitantPosition(session.Hero));

        ReleaseAndPress(root, Keys.D);
        Assert.Equal(arrival + new Point(1, 0), root.World.CurrentMap.GetInhabitantPosition(session.Hero));
    }

    [Fact]
    public void TheTraveller_KeepsWalkingWithTheKeyHeld()
    {
        RootScreen root = GameScreens.Create(_builder.Build());
        KeyboardInput.Hold(TimeSpan.FromMilliseconds(16), Keys.D);

        Travel(root, root.Session.Hero);
        Point arrival = root.World.CurrentMap.GetInhabitantPosition(root.Session.Hero);
        HoldForTwoSeconds(root, Keys.D);
        KeyboardInput.Hold(TimeSpan.FromMilliseconds(16));

        Assert.NotEqual(arrival, root.World.CurrentMap.GetInhabitantPosition(root.Session.Hero));
    }

    [Fact]
    public void LastLivingPlayerLeaving_SaysThatTheGameWaits_UntilTheyComeBack()
    {
        (TestGameSession session, Hero bo) = TwoPlayers(_builder);
        RootScreen root = GameScreens.Create(session);
        EventBag eventBag = new EventBag();
        session.Hero.Die(root.World, eventBag);
        GameScreens.Present(root, eventBag);

        session.RaisePlayerConnectionChanged(bo, false);
        string log = GameScreens.LogText(root);
        Assert.Contains("Bo left the game", log);
        Assert.DoesNotContain("passes its turns", log);
        Assert.Contains("The game waits for a player with a living character", log);
        Assert.Contains("Waiting for players", ScreenText.All(root.MainScreen.InhabitantInfoScreen));

        session.RaisePlayerConnectionChanged(bo, true);
        Assert.Contains("Bo is back", GameScreens.LogText(root));
        Assert.DoesNotContain("Waiting for players", ScreenText.All(root.MainScreen.InhabitantInfoScreen));
    }

    [Fact]
    public void DyingWhileTheLivingAreAway_SaysThatTheGameWaits_AfterTheDeathAndOnlyOnce()
    {
        (TestGameSession session, Hero bo) = TwoPlayers(_builder);
        RootScreen root = GameScreens.Create(session);
        session.RaisePlayerConnectionChanged(bo, false);
        EventBag eventBag = new EventBag();

        session.Hero.Die(root.World, eventBag);
        GameScreens.Present(root, eventBag);
        root.MainScreen.UpdateUI();

        List<string> log = ScreenText.Lines(root.MainScreen.LogScreen);
        int died = log.FindIndex(x => x.Contains("You are dead"));
        int waits = log.FindIndex(x => x.Contains("The game waits"));
        Assert.InRange(died, 0, waits - 1);
        Assert.Single(log, x => x.Contains("The game waits"));
    }

    [Fact]
    public void EveryoneDyingWhereThereAreNoNpcs_ShowsTheGameOver()
    {
        (TestGameSession session, Hero bo) = TwoPlayers(_builder);
        RootScreen root = GameScreens.Create(session);
        EventBag eventBag = new EventBag();

        session.Hero.Die(root.World, eventBag);
        bo.Die(root.World, eventBag);
        GameScreens.Present(root, eventBag);

        Assert.Same(root.GameOverScreen, root.ActiveScreen);
    }

    [Fact]
    public void PauseMenu_SignalsPausing_AndNamingASaveStaysPaused()
    {
        RootScreen root = GameScreens.Create(_builder.Build());
        List<bool> signals = new List<bool>();
        root.OnPauseChangedSignal += paused => signals.Add(paused);

        root.OpenPauseMenu();
        root.OpenSaveGameScreen();
        root.OpenPauseMenu();
        root.OpenMainScreen();
        root.OpenInventory();
        root.OpenMainScreen();

        Assert.Equal(new[] { true, false }, signals);
    }
}
