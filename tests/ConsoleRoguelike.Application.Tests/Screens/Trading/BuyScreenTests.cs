using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Trading;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;
using ConsoleRoguelike.GameRules.Characters.Actions;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Screens.Trading;

[Collection(SadConsoleCollection.Name)]
public class BuyScreenTests
{
    private readonly Blacksmith _seller = new Blacksmith(Guid.NewGuid(), "Rickard");
    private readonly Item _sword = DemoItemFactory.Create(typeof(LongSword));
    private readonly Item _apple = DemoItemFactory.Create(typeof(Apple));
    private readonly World _world;
    private readonly RootScreen _root;
    private readonly BuyScreen _screen;

    public BuyScreenTests()
    {
        _seller.AddItem(_sword);
        _seller.AddItem(_apple);
        _world = new TestWorldBuilder().WithInhabitant(_seller, new Point(6, 5)).Build();
        _root = GameScreens.Create(_world);
        _root.OpenBuyScreen(_seller);
        _screen = _root.BuyScreen;
    }

    private int Price(params Item[] items)
    {
        return items.Sum(x => BuyItemsAction.CalculateBuyPrice(x, _world.Players[0], _seller));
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
    public void SetSeller_ListsTheSellerItemsWithTheirPricesAndBothGolds()
    {
        _world.Players[0].AlterGold(7, new EventBag());
        _root.OpenBuyScreen(_seller);

        List<string> lines = ScreenText.Lines(_screen);

        Assert.Contains(lines, x => x.Contains("Long Sword") && x.Contains($"${Price(_sword)}"));
        Assert.Contains(lines, x => x.Contains("Your Gold : $7") && x.Contains("Trader's Gold : $0"));
        Assert.Contains("[Q] Switch to Sell menu", lines);
    }

    [Fact]
    public void SelectingAnAffordableItem_OffersToBuyIt()
    {
        _world.Players[0].AlterGold(10000, new EventBag());

        Select(_sword);

        Assert.Contains($"Buy price : ${Price(_sword)}", ScreenText.Lines(_screen));
        Assert.Contains("[B] Buy", ScreenText.Lines(_screen));
    }

    [Fact]
    public void SelectingAnUnaffordableItem_SaysThereIsNotEnoughGold()
    {
        Select(_sword);

        Assert.Contains("[B] Buy (Not enough gold)", ScreenText.Lines(_screen));
    }

    [Fact]
    public void SelectingSeveralItemsOrAStack_OffersToBuyThemAll()
    {
        _world.Players[0].AlterGold(10000, new EventBag());

        Select(_sword, _apple);
        Assert.Contains($"Buy price : ${Price(_sword, _apple)}", ScreenText.Lines(_screen));
        Assert.Contains("[B] Buy all", ScreenText.Lines(_screen));

        ItemStack stack = new ItemStack(_apple);
        stack.AddItem(DemoItemFactory.Create(typeof(Apple)));
        _screen.OnSelectedItemsUpdated(new List<ItemStack> { stack }, new List<Item>());
        Assert.Contains("[B] Buy all", ScreenText.Lines(_screen));

        _world.Players[0].AlterGold(-10000, new EventBag());
        _screen.OnSelectedItemsUpdated(new List<ItemStack> { stack }, new List<Item>());
        Assert.Contains("[B] Buy all (Not enough gold)", ScreenText.Lines(_screen));
        Select(_sword, _apple);
        Assert.Contains("[B] Buy all (Not enough gold)", ScreenText.Lines(_screen));

        _screen.OnSelectedItemsUpdated(new List<ItemStack> { new ItemStack(_sword) }, new List<Item>());
        Assert.Contains("[B] Buy (Not enough gold)", ScreenText.Lines(_screen));
        Select();
        Assert.Contains("No Item selected", ScreenText.Lines(_screen));
    }

    [Fact]
    public void B_WithEnoughGold_QueuesTheBuyAndKeepsTheShopOpen()
    {
        _world.Players[0].AlterGold(10000, new EventBag());
        Select(_sword);

        Assert.True(Press(Keys.B));

        BuyItemsAction buy = Assert.IsType<BuyItemsAction>(_world.Players[0].GetAction(_world));
        Assert.Equal(new[] { _sword }, buy.Items);
        Assert.Same(_seller, buy.Seller);
        Assert.Same(_screen, _root.ActiveScreen);
    }

    [Fact]
    public void BuyingTwoItemsInSequence_RefreshesStockAndKeepsTheLastSp()
    {
        PlayerCharacter hero = _root.Session.Hero;
        hero.AlterGold(Price(_sword, _apple), new EventBag());
        hero.AlterResourceCurrentValue(CharacterResource.Sp, 1 - hero.GetResourceCurrentValue(CharacterResource.Sp), new EventBag());
        GameScreens.Press(_root, Keys.S);
        GameScreens.Press(_root, Keys.B);

        Assert.True(hero.HasItem(_sword));
        Assert.DoesNotContain(ScreenText.Lines(_screen), line => line.Contains("Long Sword"));
        Assert.Same(_screen, _root.ActiveScreen);

        GameScreens.Press(_root, Keys.S);
        GameScreens.Press(_root, Keys.B);

        Assert.True(hero.HasItem(_apple));
        Assert.Equal(1, hero.GetResourceCurrentValue(CharacterResource.Sp));
        Assert.Same(_screen, _root.ActiveScreen);
    }

    [Fact]
    public void B_WithoutEnoughGold_DoesNothing()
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
        Assert.Null(_world.Players[0].GetAction(_world));
    }

    [Fact]
    public void Q_SwitchesToTheSellScreen()
    {
        Press(Keys.Q);

        Assert.Same(_root.SellScreen, _root.ActiveScreen);
    }

    [Fact]
    public void ClickingTheSwitchButton_SwitchesToTheSellScreen()
    {
        TradeModeScreen tradeMode = _screen.ContainedScreen.Children.OfType<TradeModeScreen>().Single();

        MouseInput.Click(tradeMode.ContainedScreen, new Point(tradeMode.ContainedScreen.Width / 2, 1));

        Assert.Same(_root.SellScreen, _root.ActiveScreen);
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
        _seller.AddItem(DemoItemFactory.Create(typeof(Apple)));
        _root.OpenBuyScreen(_seller);
        BuyListScreen list = _screen.ContainedScreen.Children.OfType<BuyListScreen>().Single();
        int rowsBefore = ScreenText.Lines(list).Count(x => x.Contains($"${Price(_apple)}"));

        ListSurfaces.ToggleRow(list, ScreenText.Lines(list).FindIndex(x => x.Contains("Apple")) - 2);

        Assert.True(ScreenText.Lines(list).Count(x => x.Contains($"${Price(_apple)}")) > rowsBefore);
    }

    [Fact]
    public void WhatTheTraderWears_IsNotListed()
    {
        _seller.EquipItem(_sword, GameRules.Characters.Bodies.BodyPart.MainHand, new EventBag());

        _root.OpenBuyScreen(_seller);

        Assert.DoesNotContain(ScreenText.Lines(_screen), x => x.Contains("Long Sword"));
        Assert.Contains(ScreenText.Lines(_screen), x => x.Contains("Apple"));
        _root.MainScreen.UpdateUI();
        Assert.DoesNotContain(ScreenText.Lines(_screen), x => x.Contains("Long Sword"));
    }
}
