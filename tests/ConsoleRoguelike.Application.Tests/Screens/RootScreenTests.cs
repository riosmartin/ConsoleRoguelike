using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Main.States;
using ConsoleRoguelike.Application.Screens.Skills;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Items.Instances.Wands;
using ConsoleRoguelike.GameRules.Characters.Actions;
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
        Assert.Same(root.World, root.Engine.World);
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
            () => { root.InventoryAbilityItemTargetScreen.SetOwner(world.Hero, new ConsoleRoguelike.Demo.Skills.Abilities.BlackMagic.RottingFeastAbility()); root.SetActiveScreen(root.InventoryAbilityItemTargetScreen); },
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

        Assert.Contains("WalkAction failed with result InvalidMovementResult", GameScreens.LogText(root));
    }

    [Fact]
    public void UsingAWandFromTheInventory_SwitchesToTileTargeting()
    {
        SparkWand wand = (SparkWand)DemoItemFactory.Create(typeof(SparkWand));
        World world = _builder.Build();
        world.Hero.AddItem(wand);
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
        SkillsListScreen list = OpenSkillsAndExpand(root, 2);
        ListSurfaces.ClickRow(list, 3);

        root.ProcessKeyboard(KeyboardInput.Press(Keys.F));

        AssertOnlyActive(root, root.MainScreen);
        CastSelfTargetAbilityAction cast = Assert.IsType<CastSelfTargetAbilityAction>(world.Hero.GetAction(world));
        Assert.IsType<ConsoleRoguelike.Demo.Skills.Abilities.GreenMagic.BerrycraftAbility>(cast.Ability);
    }

    [Fact]
    public void CastingAnItemTargetAbility_OpensTheItemTargetScreenThenQueuesTheCast()
    {
        Apple apple = (Apple)DemoItemFactory.Create(typeof(Apple));
        World world = _builder.Build();
        world.Hero.AddItem(apple);
        RootScreen root = GameScreens.Create(world);
        SkillsListScreen list = OpenSkillsAndExpand(root, 3);
        ListSurfaces.ClickRow(list, 4);

        root.ProcessKeyboard(KeyboardInput.Press(Keys.F));
        AssertOnlyActive(root, root.InventoryAbilityItemTargetScreen);

        root.InventoryAbilityItemTargetScreen.OnSelectedItemsUpdated(new List<ConsoleRoguelike.Application.Screens.Inventories.ItemLists.ItemStack>(), new List<Item> { apple });
        root.ProcessKeyboard(KeyboardInput.Press(Keys.F));

        AssertOnlyActive(root, root.MainScreen);
        CastItemTargetAbilityAction cast = Assert.IsType<CastItemTargetAbilityAction>(world.Hero.GetAction(world));
        Assert.Same(apple, cast.TargetItem);
    }
}
