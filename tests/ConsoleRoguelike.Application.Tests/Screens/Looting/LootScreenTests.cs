using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Looting;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;
using ConsoleRoguelike.GameRules.Characters.Actions;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Screens.Looting;

[Collection(SadConsoleCollection.Name)]
public class LootScreenTests
{
    private readonly World _world;
    private readonly RootScreen _root;
    private readonly LootScreen _screen;
    private readonly Item _apple = DemoItemFactory.Create(typeof(Apple));
    private readonly Item _sword = DemoItemFactory.Create(typeof(LongSword));

    public LootScreenTests()
    {
        _world = new TestWorldBuilder().Build();
        _world.CurrentMap.AddItem(_apple, new Point(5, 5), new EventBag());
        _world.CurrentMap.AddItem(_sword, new Point(5, 5), new EventBag());
        _root = GameScreens.Create(_world);
        _root.OpenLootScreen(new Point(5, 5));
        _screen = _root.LootScreen;
    }

    private bool Press(Keys key)
    {
        return _screen.ProcessKeyboard(KeyboardInput.Press(key));
    }

    [Fact]
    public void SetTilePosition_ListsTheItemsOnTheTile()
    {
        List<string> lines = ScreenText.Lines(_screen);

        Assert.Contains(lines, x => x.Contains("Apple"));
        Assert.Contains(lines, x => x.Contains("Long Sword"));
    }

    [Fact]
    public void G_WithoutSelection_QueuesLootingEverythingAndCloses()
    {
        Assert.True(Press(Keys.G));

        LootItemsFromTileAction loot = Assert.IsType<LootItemsFromTileAction>(_world.Players[0].GetAction(_world));
        Assert.Equal(new[] { _apple, _sword }, loot.Items);
        Assert.Equal(new Point(5, 5), loot.Position);
        Assert.Same(_root.MainScreen, _root.ActiveScreen);
    }

    [Fact]
    public void G_WithASelection_QueuesLootingOnlyTheSelectedItems()
    {
        _screen.OnSelectedItemsUpdated(new List<ItemStack>(), new List<Item> { _sword });

        Assert.True(Press(Keys.G));

        Assert.Equal(new[] { _sword }, Assert.IsType<LootItemsFromTileAction>(_world.Players[0].GetAction(_world)).Items);
    }

    [Fact]
    public void Selections_ShowTheirDetailsAndPickUpAction()
    {
        _screen.OnSelectedItemsUpdated(new List<ItemStack>(), new List<Item> { _sword });
        Assert.Contains("[G] Pick Up", ScreenText.Lines(_screen));

        _screen.OnSelectedItemsUpdated(new List<ItemStack> { new ItemStack(_apple) }, new List<Item>());
        Assert.Contains("[G] Pick Up", ScreenText.Lines(_screen));

        ItemStack stack = new ItemStack(_apple);
        stack.AddItem(DemoItemFactory.Create(typeof(Apple)));
        _screen.OnSelectedItemsUpdated(new List<ItemStack> { stack }, new List<Item>());
        Assert.Contains("[G] Pick all up", ScreenText.Lines(_screen));

        _screen.OnSelectedItemsUpdated(new List<ItemStack>(), new List<Item> { _sword, _apple });
        Assert.Contains("2 Items selected", ScreenText.Lines(_screen));

        _screen.OnSelectedItemsUpdated(new List<ItemStack>(), new List<Item>());
        Assert.Contains("[G] Pick all up", ScreenText.Lines(_screen));
    }

    [Theory]
    [InlineData(Keys.W)]
    [InlineData(Keys.Up)]
    [InlineData(Keys.S)]
    [InlineData(Keys.Down)]
    public void ScrollKeys_AreHandled(Keys key)
    {
        Assert.True(Press(key));
    }

    [Fact]
    public void Escape_ReturnsToTheMainScreen()
    {
        Assert.True(Press(Keys.Escape));
        Assert.False(Press(Keys.Z));

        Assert.Same(_root.MainScreen, _root.ActiveScreen);
    }

    [Fact]
    public void Refresh_WhenTheSelectedItemIsTaken_PicksUpWhatIsLeft()
    {
        _screen.ContainedScreen.Children.OfType<LootingListScreen>().Single().SelectVisibleRow(1);

        _world.CurrentMap.RemoveItem(_sword, new Point(5, 5), new EventBag());
        _root.MainScreen.UpdateUI();

        Assert.DoesNotContain(ScreenText.Lines(_screen), x => x.Contains("Long Sword"));
        Assert.True(Press(Keys.G));
        Assert.Equal(new[] { _apple }, Assert.IsType<LootItemsFromTileAction>(_world.Players[0].GetAction(_world)).Items);
    }

    [Fact]
    public void Refresh_OnAnotherMapWithAPileInTheSamePlace_Closes()
    {
        TileMap map = new TileMap(new Tile[20, 20]);
        map.AddItem(DemoItemFactory.Create(typeof(Apple)), new Point(5, 5), new EventBag());

        _world.ChangeMap(map, new Point(1, 1), _world.Players[0]);
        _root.MainScreen.UpdateUI();

        Assert.Same(_root.MainScreen, _root.ActiveScreen);
    }
}
