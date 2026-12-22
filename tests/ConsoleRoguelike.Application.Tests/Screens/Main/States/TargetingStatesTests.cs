using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Main.States;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Inhabitants.Campfires;
using ConsoleRoguelike.Demo.Inhabitants.Resources;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Axes;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Items.Instances.Wands;
using ConsoleRoguelike.Demo.Items.Instances.Ammunition;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Bows;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.Demo.Skills.Abilities.RedMagic;
using ConsoleRoguelike.GameRules.Characters.Actions;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Screens.Main.States;

/// <summary>
/// The cursor-based states: <see cref="LookAtState"/>, <see cref="StealingState"/>, <see cref="AttackState"/>, <see cref="TileTargetAbilityState"/> and <see cref="TileTargetItemState"/>.
/// </summary>
[Collection(SadConsoleCollection.Name)]
public class TargetingStatesTests
{
    private readonly Citizen _citizen = new Citizen(Guid.NewGuid(), "Bob");
    private readonly TestWorldBuilder _builder = new TestWorldBuilder();

    private RootScreen CreateRoot(Point citizenPosition)
    {
        return GameScreens.Create(_builder.WithInhabitant(_citizen, citizenPosition).Build());
    }

    private static T Enter<T>(RootScreen root, T state) where T : MainScreenState
    {
        root.MainScreen.SetState(state);
        return state;
    }

    private static Color CursorColor(RootScreen root)
    {
        return Assert.Single(TargetCursors(root)).Surface[0].Foreground;
    }

    private static IEnumerable<ScreenSurface> TargetCursors(RootScreen root) =>
        root.MainScreen.MapScreen.ContainedScreen.Children.OfType<ScreenSurface>().Where(surface => surface.Width == 1 && surface.Height == 1);

    [Fact]
    public void TargetCursor_ChangesColorForEachTargetingAction()
    {
        Point target = new Point(6, 5);
        Point empty = new Point(5, 6);
        RootScreen root = CreateRoot(target);
        var hero = root.Session.Hero;
        EventBag events = new EventBag();
        hero.AlterBonusSkill(CharacterSkill.RedMagic, 1, events);
        hero.AlterResourceMaxValue(CharacterResource.RedMana, 5, events);
        hero.AlterResourceCurrentValue(CharacterResource.RedMana, 5, events);
        SparkWand wand = (SparkWand)DemoItemFactory.Create(typeof(SparkWand));
        hero.AddItem(wand);

        LookAtState look = Enter(root, new LookAtState(root.MainScreen, root.World, root));
        look.OnTileMouseOver(empty);
        Assert.Equal(Color.White, CursorColor(root));

        MainScreenState[] states =
        {
            new AttackState(root.MainScreen, root.World, root),
            new StealingState(root.MainScreen, root.World, root),
            new TileTargetAbilityState(root.MainScreen, root.World, root, new SparkAbility()),
            new TileTargetItemState(root.MainScreen, root.World, root, wand),
        };
        foreach (MainScreenState state in states)
        {
            Enter(root, state);
            state.OnTileMouseOver(target);
            Assert.Equal(Color.White, CursorColor(root));
            ScreenSurface cursor = Assert.Single(TargetCursors(root));
            cursor.IsDirty = false;
            state.OnTileMouseOver(empty);
            Assert.Equal(Color.Red, CursorColor(root));
            Assert.True(cursor.IsDirty);
            cursor.IsDirty = false;
            state.OnTileMouseOver(target);
            Assert.Equal(Color.White, CursorColor(root));
            Assert.True(cursor.IsDirty);
        }
    }

    [Fact]
    public void Attack_RangedPreviewUsesDodgeResistanceAndCrit_AndSubmitsMainHandShot()
    {
        Point position = new Point(8, 5);
        RootScreen root = CreateRoot(position);
        EventBag events = new EventBag();
        PlayerCharacter hero = root.Session.Hero;
        hero.EquipItem(new LongBow(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron), BodyPart.MainHand, events);
        hero.AddItem(new Arrow(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0)));
        hero.AlterStat(CharacterStat.RangedCrit, 10, events);
        _citizen.AlterStat(CharacterStat.Dodge, 20, events);
        _citizen.AlterStat(CharacterStat.PhysicalResistance, 50, events);

        AttackState state = Enter(root, new AttackState(root.MainScreen, root.World, root));
        state.OnTileMouseOver(position);
        Assert.Equal(Color.White, CursorColor(root));
        List<string> lines = ScreenText.Lines(root.MainScreen.InhabitantInfoScreen);
        Assert.Contains("Hit 58.4% Crit 8.8%", lines);
        Assert.Contains("Exp. damage: 33", lines);
        Assert.Single(hero.GetItems().OfType<Arrow>());
        Assert.Equal(100, _citizen.GetResourceCurrentValue(CharacterResource.Hp));

        state.OnTileClicked(position);
        RangedAttackAction action = Assert.IsType<RangedAttackAction>(hero.GetAction(root.World));
        Assert.Same(_citizen, action.IntendedTarget);
        Assert.Equal(position, action.Target);
        Assert.DoesNotContain(ScreenText.Lines(root.MainScreen.InhabitantInfoScreen), x => x.StartsWith("Exp. damage:"));
    }

    [Fact]
    public void Attack_RangedPreviewMarksInterveningCharacterAndCancelsCleanly()
    {
        Point position = new Point(8, 5);
        Citizen blocker = new Citizen(Guid.NewGuid(), "Blocker");
        _builder.WithInhabitant(blocker, new Point(7, 5));
        RootScreen root = CreateRoot(position);
        EventBag events = new EventBag();
        PlayerCharacter hero = root.Session.Hero;
        hero.EquipItem(new LongBow(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron), BodyPart.MainHand, events);
        hero.AddItem(new Arrow(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0)));

        AttackState state = Enter(root, new AttackState(root.MainScreen, root.World, root));
        state.OnTileMouseOver(position);
        var map = root.MainScreen.MapScreen;
        ScreenSurface overlay = map.ContainedScreen.Children.OfType<ScreenSurface>().ElementAt(3);
        Assert.Equal(250, overlay.Surface[map.WorldToScreenPosition(new Point(6, 5))].Glyph);
        Assert.Equal(88, overlay.Surface[map.WorldToScreenPosition(new Point(7, 5))].Glyph);
        Assert.Contains("Blocker", ScreenText.All(root.MainScreen.InhabitantInfoScreen));
        GameScreens.Press(root, Keys.Escape);
        Assert.Equal(0, overlay.Surface[map.WorldToScreenPosition(new Point(7, 5))].Glyph);
    }

    [Fact]
    public void Attack_MeleePredictionRefreshesWithAStationaryMouse()
    {
        Point position = new Point(6, 5);
        RootScreen root = CreateRoot(position);
        var map = root.MainScreen.MapScreen;
        MouseInput.MoveTo((IScreenSurface)map.ContainedScreen.Children.First(), map.WorldToScreenPosition(position));
        AttackState state = Enter(root, new AttackState(root.MainScreen, root.World, root));
        state.OnTileMouseOver(position);
        Assert.Contains("Hit 100% Crit 0%", ScreenText.Lines(root.MainScreen.InhabitantInfoScreen));
        _citizen.AlterStat(CharacterStat.Dodge, 20, new EventBag());
        root.MainScreen.UpdateUI();
        Assert.Contains("Hit 80% Crit 0%", ScreenText.Lines(root.MainScreen.InhabitantInfoScreen));
        Assert.Contains("Exp. damage: 1", ScreenText.Lines(root.MainScreen.InhabitantInfoScreen));
    }

    [Fact]
    public void Attack_RangedWithoutAmmoShowsTheReasonAndClearsOnMouseExit()
    {
        Point position = new Point(8, 5);
        RootScreen root = CreateRoot(position);
        root.Session.Hero.EquipItem(new LongBow(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron), BodyPart.MainHand, new EventBag());
        AttackState state = Enter(root, new AttackState(root.MainScreen, root.World, root));
        state.OnTileMouseOver(position);
        Assert.Equal(Color.Red, CursorColor(root));
        Assert.Contains(ScreenText.Lines(root.MainScreen.InhabitantInfoScreen), x => x.Contains("ammunition"));
        state.OnTileMouseOver(Point.None);
        Assert.DoesNotContain(ScreenText.Lines(root.MainScreen.InhabitantInfoScreen), x => x.Contains("ammunition"));
    }

    [Theory]
    [InlineData(Keys.L)]
    [InlineData(Keys.Escape)]
    public void LookAt_WhileShiftIsHeld_StaysActive(Keys key)
    {
        RootScreen root = CreateRoot(new Point(8, 8));
        GameScreens.Press(root, Keys.LeftShift);

        GameScreens.Press(root, Keys.LeftShift, key);

        Assert.Same(root.MainScreen, root.ActiveScreen);
        Assert.IsType<LookAtState>(root.MainScreen.State);
    }

    [Theory]
    [InlineData(Keys.T)]
    [InlineData(Keys.F)]
    [InlineData(Keys.H)]
    public void Escape_ClearsTargetingBeforeItCanOpenThePauseMenu(Keys targetingKey)
    {
        RootScreen root = CreateRoot(new Point(8, 8));
        GameScreens.Press(root, targetingKey);
        ScreenSurface cursor = Assert.Single(TargetCursors(root));
        Assert.Equal(9, cursor.Surface[0].Glyph);
        Assert.Equal(Color.Transparent, cursor.Surface[0].Background);

        GameScreens.Press(root, Keys.Escape);

        Assert.Same(root.MainScreen, root.ActiveScreen);
        Assert.IsType<DefaultState>(root.MainScreen.State);
        Assert.DoesNotContain(cursor, root.MainScreen.MapScreen.ContainedScreen.Children);
        GameScreens.Press(root, Keys.Escape);
        Assert.Same(root.PauseMenuScreen, root.ActiveScreen);
    }

    [Fact]
    public void Gather_PreviewsTheBestToolAndCollectsWood()
    {
        Point position = new Point(6, 5);
        Tree tree = new Tree(Guid.NewGuid());
        RootScreen root = GameScreens.Create(_builder.WithInhabitant(tree, position).WithTile(position, Tile.ForestFloor).Build());
        HandAxe axe = new HandAxe(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(50), Material.Iron);
        root.Session.Hero.AddItem(axe);
        GameScreens.Press(root, Keys.H);
        GatherState state = Assert.IsType<GatherState>(root.MainScreen.State);
        state.OnTileMouseOver(position);
        Assert.Equal(Color.White, CursorColor(root));
        string preview = ScreenText.All(root.MainScreen.InhabitantInfoScreen);
        Assert.Contains("Tree", preview);
        Assert.Contains("Wood Log", preview);
        Assert.Contains("Iron Hand Axe", preview);
        Assert.Contains("Condition 100 (-1)", preview);
        Assert.Contains("Quality 48-58", preview);

        state.OnTileClicked(position);
        GameLoop.Settle(root);
        Assert.Single(root.Session.Hero.GetItems().OfType<WoodLog>());
        Assert.Equal(99, axe.Condition.CurrentValue);
        Assert.Contains("Gathered", GameScreens.LogText(root));
        Assert.Equal(root.World.CurrentMap.InhabitantExists(tree), root.MainScreen.MapScreen.InhabitantExists(tree));
        Assert.IsType<DefaultState>(root.MainScreen.State);
    }

    [Fact]
    public void Gather_MissingToolShowsTheReasonAndDoesNotGather()
    {
        Point position = new Point(6, 5);
        IronVein vein = new IronVein(Guid.NewGuid());
        RootScreen root = GameScreens.Create(_builder.WithInhabitant(vein, position).WithTile(position, Tile.CavernWall).Build());
        GameScreens.Press(root, Keys.H);
        GatherState state = Assert.IsType<GatherState>(root.MainScreen.State);
        state.OnTileMouseOver(position);
        Assert.Equal(Color.Red, CursorColor(root));
        Assert.Contains("You need a pickaxe", ScreenText.All(root.MainScreen.InhabitantInfoScreen));
        state.OnTileClicked(position);
        Assert.Contains("You need a pickaxe", GameScreens.LogText(root));
        Assert.Same(vein, root.World.CurrentMap.GetInhabitantAt(position));
        Assert.Empty(root.Session.Hero.GetItems());
    }

    [Fact]
    public void LookAt_OtherKeys_AreNotHandled()
    {
        RootScreen root = CreateRoot(new Point(8, 8));
        LookAtState state = Enter(root, new LookAtState(root.MainScreen, root.World, root));

        Assert.False(state.ProcessKeyboard(KeyboardInput.Press(Keys.D)));
        state.OnFinishedPresentingEvents();
        Assert.IsType<LookAtState>(root.MainScreen.State);
    }

    [Fact]
    public void LookAt_HoveringATile_ShowsWhatIsThere()
    {
        RootScreen root = CreateRoot(new Point(8, 8));
        root.World.CurrentMap.AddItem(DemoItemFactory.Create(typeof(Apple)), new Point(8, 8), new EventBag());
        LookAtState state = Enter(root, new LookAtState(root.MainScreen, root.World, root));

        state.OnTileMouseOver(new Point(8, 8));
        List<string> lines = ScreenText.Lines(root.MainScreen.InhabitantInfoScreen);
        Assert.Contains("Stone Floor", lines);
        Assert.Contains("Dropped items: 1", lines);
        Assert.Contains(lines, x => x.EndsWith("Bob"));
        Assert.Contains("100/100", lines);

        state.OnTileMouseOver(new Point(9, 9));
        lines = ScreenText.Lines(root.MainScreen.InhabitantInfoScreen);
        Assert.Contains("Stone Floor", lines);
        Assert.DoesNotContain(lines, x => x.StartsWith("Dropped items:"));
        Assert.Contains("No inhabitant in sight", lines);
        Assert.DoesNotContain(lines, x => x.EndsWith("Bob") || x.Contains('/'));
    }

    [Fact]
    public void LookAt_CampfiresAndInstallations_ShowsTheirNames()
    {
        Point firePosition = new Point(6, 5);
        Point anvilPosition = new Point(7, 5);
        World world = _builder.WithTile(firePosition, Tile.GrassFloor)
                              .WithInhabitant(new Campfire(Guid.NewGuid(), Campfire.DurationRounds), firePosition)
                              .WithTile(anvilPosition, Tile.Anvil)
                              .Build();
        world.CurrentMap.AddItem(DemoItemFactory.Create(typeof(Apple)), firePosition, new EventBag());
        RootScreen root = GameScreens.Create(world);
        LookAtState state = Enter(root, new LookAtState(root.MainScreen, root.World, root));

        state.OnTileMouseOver(firePosition);
        List<string> lines = ScreenText.Lines(root.MainScreen.InhabitantInfoScreen);
        Assert.Contains("Grass Floor", lines);
        Assert.Contains("Campfire", lines);
        Assert.Contains("Dropped items: 1", lines);

        state.OnTileMouseOver(anvilPosition);
        lines = ScreenText.Lines(root.MainScreen.InhabitantInfoScreen);
        Assert.Contains("Anvil", lines);
        Assert.DoesNotContain(lines, x => x.StartsWith("Dropped items:"));
        Assert.DoesNotContain("Campfire", lines);
    }

    [Fact]
    public void LookAt_ClickingATile_KeepsLooking()
    {
        RootScreen root = CreateRoot(new Point(8, 8));
        LookAtState state = Enter(root, new LookAtState(root.MainScreen, root.World, root));

        state.OnTileClicked(new Point(8, 8));

        Assert.Same(state, root.MainScreen.State);
    }

    [Fact]
    public void Stealing_T_ReturnsToTheDefaultState()
    {
        RootScreen root = CreateRoot(new Point(8, 8));
        StealingState state = Enter(root, new StealingState(root.MainScreen, root.World, root));

        Assert.False(state.ProcessKeyboard(KeyboardInput.Press(Keys.L)));
        Assert.True(state.ProcessKeyboard(KeyboardInput.Press(Keys.T)));
        Assert.IsType<DefaultState>(root.MainScreen.State);
    }

    [Fact]
    public void Stealing_HoveringATile_ShowsWhatIsThere()
    {
        RootScreen root = CreateRoot(new Point(5, 6));
        StealingState state = Enter(root, new StealingState(root.MainScreen, root.World, root));

        state.OnTileMouseOver(new Point(5, 6));
        state.OnFinishedPresentingEvents();

        Assert.Contains(ScreenText.Lines(root.MainScreen.InhabitantInfoScreen), x => x.EndsWith("Bob"));
    }

    [Fact]
    public void Stealing_ClickingAnEmptyTile_LogsThatThereIsNothingToSteal()
    {
        RootScreen root = CreateRoot(new Point(8, 8));
        StealingState state = Enter(root, new StealingState(root.MainScreen, root.World, root));

        state.OnTileClicked(new Point(5, 6));

        Assert.Contains("Nothing to steal in that position", GameScreens.LogText(root));
        Assert.IsType<DefaultState>(root.MainScreen.State);
        Assert.Same(root.MainScreen, root.ActiveScreen);
    }

    [Fact]
    public void Stealing_ClickingAFarTarget_LogsThatItIsTooFar()
    {
        RootScreen root = CreateRoot(new Point(8, 8));
        StealingState state = Enter(root, new StealingState(root.MainScreen, root.World, root));

        state.OnTileClicked(new Point(8, 8));

        Assert.Contains("You are too far away to steal from that", GameScreens.LogText(root));
        Assert.Same(root.MainScreen, root.ActiveScreen);
    }

    [Fact]
    public void Stealing_ClickingAnAdjacentTarget_OpensTheStealingScreen()
    {
        RootScreen root = CreateRoot(new Point(5, 6));
        StealingState state = Enter(root, new StealingState(root.MainScreen, root.World, root));

        state.OnTileClicked(new Point(5, 6));

        Assert.Same(root.StealingScreen, root.ActiveScreen);
        Assert.IsType<DefaultState>(root.MainScreen.State);
    }

    [Fact]
    public void Attack_F_ReturnsToTheDefaultState()
    {
        RootScreen root = CreateRoot(new Point(8, 8));
        AttackState state = Enter(root, new AttackState(root.MainScreen, root.World, root));

        Assert.False(state.ProcessKeyboard(KeyboardInput.Press(Keys.L)));
        Assert.True(state.ProcessKeyboard(KeyboardInput.Press(Keys.F)));
        Assert.IsType<DefaultState>(root.MainScreen.State);
    }

    [Fact]
    public void Attack_HoveringATile_ShowsWhatIsThere()
    {
        RootScreen root = CreateRoot(new Point(5, 6));
        AttackState state = Enter(root, new AttackState(root.MainScreen, root.World, root));

        state.OnTileMouseOver(new Point(5, 6));
        state.OnFinishedPresentingEvents();

        Assert.Contains(ScreenText.Lines(root.MainScreen.InhabitantInfoScreen), x => x.EndsWith("Bob"));
    }

    [Fact]
    public void Attack_ClickingAPeacefulAdjacentCharacter_AttacksItAndTheLogShowsTheConsequences()
    {
        RootScreen root = CreateRoot(new Point(5, 6));
        AttackState state = Enter(root, new AttackState(root.MainScreen, root.World, root));

        state.OnTileClicked(new Point(5, 6));
        GameLoop.Settle(root);

        Assert.IsType<DefaultState>(root.MainScreen.State);
        Assert.Equal(99, _citizen.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Contains("You attacked Citizen Bob for 1 Damage", GameScreens.LogText(root));
        Assert.Contains("The guards are now hostile to you!", GameScreens.LogText(root));
    }

    [Fact]
    public void Attack_TheBlacksmith_IsAttackedInsteadOfStartingTheDialog()
    {
        _builder.WithInhabitant(new Blacksmith(Guid.NewGuid(), "Rickard"), new Point(6, 5));
        RootScreen root = CreateRoot(new Point(8, 8));

        Enter(root, new AttackState(root.MainScreen, root.World, root)).OnTileClicked(new Point(6, 5));

        Assert.Equal(new Point(6, 5), Assert.IsType<MeleeAttackAction>(root.Session.Hero.GetAction(root.World)).Target);
        Assert.IsType<DefaultState>(root.MainScreen.State);
    }

    [Theory]
    [InlineData(6, 6)]
    [InlineData(5, 8)]
    public void Attack_ClickingATargetThatIsNotAdjacent_LogsThatItIsTooFar(int x, int y)
    {
        RootScreen root = CreateRoot(new Point(x, y));

        AttackState state = Enter(root, new AttackState(root.MainScreen, root.World, root));
        state.OnTileMouseOver(new Point(x, y));
        Assert.Equal(Color.Red, CursorColor(root));
        state.OnTileClicked(new Point(x, y));

        Assert.Contains("You are too far away to attack that", GameScreens.LogText(root));
        Assert.Null(root.Session.Hero.GetAction(root.World));
        Assert.IsType<DefaultState>(root.MainScreen.State);
    }

    [Theory]
    [InlineData(5, 5)]
    [InlineData(4, 5)]
    [InlineData(6, 5)]
    [InlineData(30, 30)]
    public void Attack_ClickingTheHeroAnEmptyTileASignpostOrSomeoneOutOfSight_LogsThatThereIsNothingToAttack(int x, int y)
    {
        _builder.WithInhabitant(new ConsoleRoguelike.Demo.Inhabitants.Signposts.Signpost(Guid.NewGuid(), default), new Point(6, 5));
        RootScreen root = CreateRoot(new Point(30, 30));

        Enter(root, new AttackState(root.MainScreen, root.World, root)).OnTileClicked(new Point(x, y));

        Assert.Contains("Nothing to attack in that position", GameScreens.LogText(root));
        Assert.Null(root.Session.Hero.GetAction(root.World));
    }

    [Fact]
    public void TileTargetAbility_ClickingATile_QueuesTheCastOnIt()
    {
        RootScreen root = CreateRoot(new Point(8, 8));
        SparkAbility spark = new SparkAbility();
        TileTargetAbilityState state = Enter(root, new TileTargetAbilityState(root.MainScreen, root.World, root, spark));

        state.OnTileClicked(new Point(8, 8));

        CastTileTargetAbilityAction cast = Assert.IsType<CastTileTargetAbilityAction>(root.Session.Hero.GetAction(root.World));
        Assert.Same(spark, cast.Ability);
        Assert.Equal(new Point(8, 8), cast.TargetTile);
        Assert.IsType<DefaultState>(root.MainScreen.State);
    }

    [Fact]
    public void TileTargetAbility_Hovering_ShowsTheInhabitantOrTheHero()
    {
        RootScreen root = CreateRoot(new Point(8, 8));
        TileTargetAbilityState state = Enter(root, new TileTargetAbilityState(root.MainScreen, root.World, root, new SparkAbility()));

        state.OnTileMouseOver(new Point(8, 8));
        Assert.Contains(ScreenText.Lines(root.MainScreen.InhabitantInfoScreen), x => x.EndsWith("Bob"));

        state.OnTileMouseOver(new Point(9, 9));
        Assert.Contains("Hero Hero", ScreenText.Lines(root.MainScreen.InhabitantInfoScreen));
        Assert.False(state.ProcessKeyboard(KeyboardInput.Press(Keys.D)));
        state.OnFinishedPresentingEvents();
    }

    [Fact]
    public void TileTargetItem_ClickingATile_QueuesUsingTheItemOnIt()
    {
        RootScreen root = CreateRoot(new Point(8, 8));
        SparkWand wand = (SparkWand)DemoItemFactory.Create(typeof(SparkWand));
        TileTargetItemState state = Enter(root, new TileTargetItemState(root.MainScreen, root.World, root, wand));
        state.OnTileMouseOver(new Point(7, 7));

        state.OnTileClicked(new Point(8, 8));

        UseItemOnTileAction use = Assert.IsType<UseItemOnTileAction>(root.Session.Hero.GetAction(root.World));
        Assert.Same(wand, use.Item);
        Assert.Equal(new Point(8, 8), use.TargetTile);
        Assert.IsType<DefaultState>(root.MainScreen.State);
    }

    [Fact]
    public void TileTargetItem_Keys_AreNotHandled()
    {
        RootScreen root = CreateRoot(new Point(8, 8));
        TileTargetItemState state = Enter(root, new TileTargetItemState(root.MainScreen, root.World, root, (SparkWand)DemoItemFactory.Create(typeof(SparkWand))));

        Assert.False(state.ProcessKeyboard(KeyboardInput.Press(Keys.D)));
        state.OnFinishedPresentingEvents();
        Assert.IsType<TileTargetItemState>(root.MainScreen.State);
    }

    [Fact]
    public void Hovering_ACharacterOutOfSight_DoesNotRevealIt()
    {
        Point hiddenPosition = new Point(30, 30);
        _builder.WithTile(hiddenPosition, Tile.GrassFloor);
        RootScreen root = CreateRoot(hiddenPosition);
        root.World.CurrentMap.AddItem(DemoItemFactory.Create(typeof(Apple)), hiddenPosition, new EventBag());

        LookAtState lookState = Enter(root, new LookAtState(root.MainScreen, root.World, root));
        lookState.OnTileMouseOver(hiddenPosition);
        List<string> lines = ScreenText.Lines(root.MainScreen.InhabitantInfoScreen);
        Assert.Contains("No target selected", lines);
        Assert.DoesNotContain("Grass Floor", lines);
        Assert.DoesNotContain(lines, x => x.StartsWith("Dropped items:"));

        root.World.CurrentMap.Explore(new[] { hiddenPosition });
        lookState.OnTileMouseOver(hiddenPosition);
        lines = ScreenText.Lines(root.MainScreen.InhabitantInfoScreen);
        Assert.Contains("Grass Floor", lines);
        Assert.DoesNotContain(lines, x => x.EndsWith("Bob") || x.StartsWith("Dropped items:"));

        Enter(root, new StealingState(root.MainScreen, root.World, root)).OnTileMouseOver(hiddenPosition);
        Assert.Contains("No target selected", ScreenText.Lines(root.MainScreen.InhabitantInfoScreen));

        Enter(root, new TileTargetAbilityState(root.MainScreen, root.World, root, new SparkAbility())).OnTileMouseOver(hiddenPosition);
        Assert.Contains("Hero Hero", ScreenText.Lines(root.MainScreen.InhabitantInfoScreen));
    }

    [Fact]
    public void Stealing_ClickingATargetOutOfSight_LogsThatThereIsNothingToSteal()
    {
        RootScreen root = CreateRoot(new Point(30, 30));
        StealingState state = Enter(root, new StealingState(root.MainScreen, root.World, root));

        state.OnTileClicked(new Point(30, 30));

        Assert.Contains("Nothing to steal in that position", GameScreens.LogText(root));
    }

    [Fact]
    public void TileTarget_SparkAndWandThroughAWall_AreRejectedAndLoggedWithoutSpendingAnything()
    {
        Point behindTheWall = new Point(7, 5);
        _builder.WithTile(new Point(6, 5), Tile.StoneWall);
        RootScreen root = CreateRoot(behindTheWall);
        root.Session.Hero.AlterBonusSkill(CharacterSkill.RedMagic, 1, new EventBag());
        root.Session.Hero.AlterResourceMaxValue(CharacterResource.RedMana, 5, new EventBag());
        root.Session.Hero.AlterResourceCurrentValue(CharacterResource.RedMana, 5, new EventBag());
        SparkWand wand = (SparkWand)DemoItemFactory.Create(typeof(SparkWand));
        root.Session.Hero.AddItem(wand);
        int condition = wand.Condition.CurrentValue;

        Enter(root, new TileTargetAbilityState(root.MainScreen, root.World, root, new SparkAbility())).OnTileClicked(behindTheWall);
        GameLoop.Settle(root);
        Assert.Single(ScreenText.Lines(root.MainScreen.LogScreen), x => x.Contains("You can't see that position"));

        Enter(root, new TileTargetItemState(root.MainScreen, root.World, root, wand)).OnTileClicked(behindTheWall);
        GameLoop.Settle(root);
        Assert.Equal(2, ScreenText.Lines(root.MainScreen.LogScreen).Count(x => x.Contains("You can't see that position")));

        Assert.Equal(100, _citizen.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Equal(TurnState.PlayingTurn, root.Session.Hero.TurnState);
        Assert.Equal(5, root.Session.Hero.GetResourceCurrentValue(CharacterResource.RedMana));
        Assert.Equal(condition, wand.Condition.CurrentValue);
    }

    [Fact]
    public void TileTargetItem_WhenTheItemIsGone_ReturnsToTheDefaultState()
    {
        RootScreen root = CreateRoot(new Point(8, 8));
        SparkWand wand = (SparkWand)DemoItemFactory.Create(typeof(SparkWand));
        root.Session.Hero.AddItem(wand);
        Enter(root, new TileTargetItemState(root.MainScreen, root.World, root, wand));

        root.Session.Hero.RemoveItem(wand);
        root.MainScreen.UpdateUI();

        Assert.IsType<DefaultState>(root.MainScreen.State);
        Assert.Empty(TargetCursors(root));
    }

    [Fact]
    public void TileTargetItem_WhileTheItemIsOwned_StaysAfterTheWorldChanges()
    {
        RootScreen root = CreateRoot(new Point(8, 8));
        SparkWand wand = (SparkWand)DemoItemFactory.Create(typeof(SparkWand));
        root.Session.Hero.AddItem(wand);
        Enter(root, new TileTargetItemState(root.MainScreen, root.World, root, wand));

        root.MainScreen.UpdateUI();

        Assert.IsType<TileTargetItemState>(root.MainScreen.State);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Escape_WhileTargetingATile_CancelsWithoutUsingAnything(bool withAnItem)
    {
        RootScreen root = CreateRoot(new Point(8, 8));
        SparkWand wand = (SparkWand)DemoItemFactory.Create(typeof(SparkWand));
        root.Session.Hero.AddItem(wand);
        Enter<MainScreenState>(root, withAnItem ? new TileTargetItemState(root.MainScreen, root.World, root, wand)
                                                : new TileTargetAbilityState(root.MainScreen, root.World, root, new SparkAbility()));

        root.ProcessKeyboard(KeyboardInput.Press(Keys.Escape));

        Assert.Same(root.MainScreen, root.ActiveScreen);
        Assert.IsType<DefaultState>(root.MainScreen.State);
        Assert.Empty(TargetCursors(root));
        Assert.Null(root.Session.Hero.GetAction(root.World));
    }

    [Fact]
    public void AttackTarget_Click_SendsWhoIsOnTheTileAsTheIntendedTarget()
    {
        RootScreen root = CreateRoot(new Point(6, 5));

        Enter(root, new AttackState(root.MainScreen, root.World, root)).OnTileClicked(new Point(6, 5));

        Assert.Same(_citizen, Assert.IsType<MeleeAttackAction>(root.Session.Hero.GetAction(root.World)).IntendedTarget);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TileTargetAbility_Click_SendsWhoIsOnTheTileOrNobody(bool occupied)
    {
        RootScreen root = CreateRoot(new Point(6, 5));
        Point tile = occupied ? new Point(6, 5) : new Point(6, 6);

        Enter(root, new TileTargetAbilityState(root.MainScreen, root.World, root, new SparkAbility())).OnTileClicked(tile);

        Assert.Same(occupied ? _citizen : null, Assert.IsType<CastTileTargetAbilityAction>(root.Session.Hero.GetAction(root.World)).IntendedTarget);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TileTargetItem_Click_SendsWhoIsOnTheTileOrNobody(bool occupied)
    {
        RootScreen root = CreateRoot(new Point(6, 5));
        Point tile = occupied ? new Point(6, 5) : new Point(6, 6);
        SparkWand wand = (SparkWand)DemoItemFactory.Create(typeof(SparkWand));
        root.Session.Hero.AddItem(wand);

        Enter(root, new TileTargetItemState(root.MainScreen, root.World, root, wand)).OnTileClicked(tile);

        Assert.Same(occupied ? _citizen : null, Assert.IsType<UseItemOnTileAction>(root.Session.Hero.GetAction(root.World)).IntendedTarget);
    }
}
