using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Trading;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Items.Instances.Armor.Light;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;
using ConsoleRoguelike.GameRules.Characters.Actions;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Screens.Trading;

[Collection(SadConsoleCollection.Name)]
public class SellScreenTests
{
    private readonly Blacksmith _buyer = new Blacksmith(Guid.NewGuid(), "Rickard");
    private readonly Item _sword = DemoItemFactory.Create(typeof(LongSword));
    private readonly Item _vest = DemoItemFactory.Create(typeof(Vest));
    private readonly World _world;
    private readonly RootScreen _root;
    private readonly SellScreen _screen;

    public SellScreenTests()
    {
        _world = new TestWorldBuilder().WithInhabitant(_buyer, new Point(6, 5)).Build();
        _world.Players[0].AddItem(_sword);
        _world.Players[0].AddItem(_vest);
        _root = GameScreens.Create(_world);
        _root.OpenSellScreen(_buyer);
        _screen = _root.SellScreen;
    }

    private int Price(params Item[] items)
    {
        return items.Sum(x => SellItemsAction.CalculateSellPrice(x, _buyer, _world.Players[0]));
    }

    private void Select(params Item[] items)
    {
        _screen.OnSelectedItemsUpdated(new List<ItemStack>(), items.ToList());
    }

    private bool Press(Keys key)
    {
        return _screen.ProcessKeyboard(KeyboardInput.Press(key));
    }

    [Fact]
    public void SetBuyer_ListsTheHeroItemsWithTheirSellPrices()
    {
        List<string> lines = ScreenText.Lines(_screen);

        Assert.Contains(lines, x => x.Contains("Long Sword") && x.Contains($"${Price(_sword)}"));
        Assert.Contains("[Q] Switch to Buy menu", lines);
    }

    [Fact]
    public void Selections_OfferToSellWhenTheBuyerCanPay()
    {
        Select(_sword);
        Assert.Contains("[B] Sell (Trader lacks enough gold)", ScreenText.Lines(_screen));

        _buyer.AlterGold(10000, new EventBag());
        Select(_sword);
        Assert.Contains($"Sell price : ${Price(_sword)}", ScreenText.Lines(_screen));
        Assert.Contains("[B] Sell", ScreenText.Lines(_screen));

        Select(_sword, _vest);
        Assert.Contains("[B] Sell all", ScreenText.Lines(_screen));

        ItemStack stack = new ItemStack(_vest);
        stack.AddItem(DemoItemFactory.Create(typeof(Vest)));
        _screen.OnSelectedItemsUpdated(new List<ItemStack> { stack }, new List<Item>());
        Assert.Contains("[B] Sell all", ScreenText.Lines(_screen));

        _buyer.AlterGold(-10000, new EventBag());
        _screen.OnSelectedItemsUpdated(new List<ItemStack> { stack }, new List<Item>());
        Assert.Contains("[B] Sell all (Trader lacks enough gold)", ScreenText.Lines(_screen));
        Select(_sword, _vest);
        Assert.Contains("[B] Sell all (Trader lacks enough gold)", ScreenText.Lines(_screen));

        _screen.OnSelectedItemsUpdated(new List<ItemStack> { new ItemStack(_sword) }, new List<Item>());
        Assert.Contains("[B] Sell (Trader lacks enough gold)", ScreenText.Lines(_screen));
        Select();
        Assert.Contains("No Item selected", ScreenText.Lines(_screen));
    }

    [Fact]
    public void B_WhenTheBuyerCanPay_QueuesTheSaleAndKeepsTheShopOpen()
    {
        _buyer.AlterGold(10000, new EventBag());
        Select(_sword);

        Assert.True(Press(Keys.B));

        SellItemsAction sell = Assert.IsType<SellItemsAction>(_world.Players[0].GetAction(_world));
        Assert.Equal(new[] { _sword }, sell.Items);
        Assert.Same(_buyer, sell.Buyer);
        Assert.Same(_screen, _root.ActiveScreen);
    }

    [Fact]
    public void B_WhenTheBuyerCannotPay_DoesNothing()
    {
        Select(_sword);

        Assert.True(Press(Keys.B));

        Assert.Null(_world.Players[0].GetAction(_world));
        Assert.Same(_screen, _root.ActiveScreen);
    }

    [Fact]
    public void B_WithoutSelection_IsNotHandled()
    {
        Assert.False(Press(Keys.B));
    }

    [Fact]
    public void Q_SwitchesToTheBuyScreen()
    {
        Press(Keys.Q);

        Assert.Same(_root.BuyScreen, _root.ActiveScreen);
    }

    [Fact]
    public void ClickingTheSwitchButton_SwitchesToTheBuyScreen()
    {
        TradeModeScreen tradeMode = _screen.ContainedScreen.Children.OfType<TradeModeScreen>().Single();

        MouseInput.Click(tradeMode.ContainedScreen, new Point(tradeMode.ContainedScreen.Width / 2, 1));

        Assert.Same(_root.BuyScreen, _root.ActiveScreen);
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
    public void ExpandingAStack_ShowsEachItemPrice()
    {
        _world.Players[0].AddItem(DemoItemFactory.Create(typeof(Vest)));
        _root.OpenSellScreen(_buyer);
        SellListScreen list = _screen.ContainedScreen.Children.OfType<SellListScreen>().Single();
        int rowsBefore = ScreenText.Lines(list).Count(x => x.Contains($"${Price(_vest)}"));

        ListSurfaces.ToggleRow(list, ScreenText.Lines(list).FindIndex(x => x.Contains("Vest")) - 2);

        Assert.True(ScreenText.Lines(list).Count(x => x.Contains($"${Price(_vest)}")) > rowsBefore);
    }

    [Fact]
    public void SetBuyer_HidesWhatItDoesNotTrade()
    {
        _world.Players[0].AddItem(DemoItemFactory.Create(typeof(Apple)));

        _root.OpenSellScreen(_buyer);

        Assert.Contains(ScreenText.Lines(_screen), x => x.Contains("Long Sword"));
        Assert.DoesNotContain(ScreenText.Lines(_screen), x => x.Contains("Apple"));
    }

    [Fact]
    public void Refresh_KeepsHidingWhatTheBuyerDoesNotTrade()
    {
        _world.Players[0].AddItem(DemoItemFactory.Create(typeof(Apple)));

        _root.MainScreen.UpdateUI();

        Assert.DoesNotContain(ScreenText.Lines(_screen), x => x.Contains("Apple"));
    }
}
