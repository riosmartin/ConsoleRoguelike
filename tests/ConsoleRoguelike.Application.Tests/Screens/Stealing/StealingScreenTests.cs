using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Stealing;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;
using ConsoleRoguelike.GameRules.Characters.Actions;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Screens.Stealing;

[Collection(SadConsoleCollection.Name)]
public class StealingScreenTests
{
    private readonly Citizen _victim = new Citizen(Guid.NewGuid(), "Bob");
    private readonly Item _sword = DemoItemFactory.Create(typeof(LongSword));
    private readonly Item _apple = DemoItemFactory.Create(typeof(Apple));
    private readonly World _world;
    private readonly RootScreen _root;
    private readonly StealingScreen _screen;

    public StealingScreenTests()
    {
        _victim.AddItem(_sword);
        _victim.AddItem(_apple);
        _world = new TestWorldBuilder().WithInhabitant(_victim, new Point(6, 5)).Build();
        _root = GameScreens.Create(_world);
        _screen = _root.StealingScreen;
        _screen.SetTarget(_victim);
        _root.SetActiveScreen(_screen);
    }

    private string Chance(params Item[] items)
    {
        return ItemPresentationUtils.GetStealChanceString(StealItemsAction.GetStealChance(_world.Players[0], _victim, items.ToList()));
    }

    private bool Press(Keys key)
    {
        return _screen.ProcessKeyboard(KeyboardInput.Press(key));
    }

    [Fact]
    public void SetTarget_ListsTheVictimItemsWithTheirStealChances()
    {
        List<string> lines = ScreenText.Lines(_screen);

        Assert.Contains(lines, x => x.Contains("Long Sword") && x.Contains(Chance(_sword)));
        Assert.Contains(lines, x => x.Contains("Stealing vs their"));
    }

    [Fact]
    public void Selections_ShowTheStealChance()
    {
        _screen.OnSelectedItemsUpdated(new List<ItemStack>(), new List<Item> { _sword });
        Assert.Contains($"[T] Steal ({Chance(_sword)})", ScreenText.Lines(_screen));

        _screen.OnSelectedItemsUpdated(new List<ItemStack>(), new List<Item> { _sword, _apple });
        Assert.Contains($"[T] Steal All ({Chance(_sword, _apple)})", ScreenText.Lines(_screen));

        ItemStack stack = new ItemStack(_apple);
        stack.AddItem(DemoItemFactory.Create(typeof(Apple)));
        _screen.OnSelectedItemsUpdated(new List<ItemStack> { stack }, new List<Item>());
        Assert.Contains(ScreenText.Lines(_screen), x => x.StartsWith("[T] Steal All"));

        _screen.OnSelectedItemsUpdated(new List<ItemStack> { new ItemStack(_sword) }, new List<Item>());
        Assert.Contains($"[T] Steal ({Chance(_sword)})", ScreenText.Lines(_screen));

        _screen.OnSelectedItemsUpdated(new List<ItemStack>(), new List<Item>());
        Assert.DoesNotContain(ScreenText.Lines(_screen), x => x.StartsWith("[T]"));
    }

    [Fact]
    public void T_WithASelection_QueuesTheStealAndCloses()
    {
        _screen.OnSelectedItemsUpdated(new List<ItemStack>(), new List<Item> { _apple });

        Assert.True(Press(Keys.T));

        StealItemsAction steal = Assert.IsType<StealItemsAction>(_world.Players[0].GetAction(_world));
        Assert.Equal(new[] { _apple }, steal.Items);
        Assert.Same(_victim, steal.Target);
        Assert.Same(_root.MainScreen, _root.ActiveScreen);
    }

    [Fact]
    public void T_WithoutSelection_IsNotHandled()
    {
        Assert.False(Press(Keys.T));
        Assert.Null(_world.Players[0].GetAction(_world));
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

        Assert.Same(_root.MainScreen, _root.ActiveScreen);
    }

    [Fact]
    public void ExpandingAStack_ShowsEachItemChance()
    {
        _victim.AddItem(DemoItemFactory.Create(typeof(Apple)));
        _screen.SetTarget(_victim);
        StealingListScreen list = _screen.ContainedScreen.Children.OfType<StealingListScreen>().Single();
        int rowsBefore = ScreenText.Lines(list).Count(x => x.Contains("Apple"));

        ListSurfaces.ToggleRow(list, ScreenText.Lines(list).FindIndex(x => x.Contains("Apple")) - 2);

        Assert.Equal(rowsBefore + 2, ScreenText.Lines(list).Count(x => x.Contains("Apple")));
    }

    [Fact]
    public void Refresh_WhenTheSelectedItemIsGone_CannotStealIt()
    {
        _screen.ContainedScreen.Children.OfType<StealingListScreen>().Single().SelectVisibleRow(0);

        _victim.RemoveItem(_sword);
        _root.MainScreen.UpdateUI();

        Assert.False(Press(Keys.T));
        Assert.DoesNotContain(ScreenText.Lines(_screen), x => x.Contains("Long Sword"));
    }

    [Fact]
    public void WhatATraderWears_IsNotListed()
    {
        Blacksmith trader = new Blacksmith(Guid.NewGuid(), "Rickard");
        Item worn = DemoItemFactory.Create(typeof(LongSword));
        trader.AddItem(worn);
        trader.AddItem(DemoItemFactory.Create(typeof(Apple)));
        trader.EquipItem(worn, GameRules.Characters.Bodies.BodyPart.MainHand, new EventBag());
        _world.CurrentMap.AddInhabitant(trader, new Point(5, 6));

        _screen.SetTarget(trader);

        Assert.DoesNotContain(ScreenText.Lines(_screen), x => x.Contains("Long Sword"));
        Assert.Contains(ScreenText.Lines(_screen), x => x.Contains("Apple"));
        _root.MainScreen.UpdateUI();
        Assert.DoesNotContain(ScreenText.Lines(_screen), x => x.Contains("Long Sword"));
    }
}
