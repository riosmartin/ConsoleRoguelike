using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Inventories;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemTarget.Abilities;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;
using ConsoleRoguelike.Demo.Skills.Abilities.BlackMagic;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Screens.Inventories.ItemTarget.Abilities;

[Collection(SadConsoleCollection.Name)]
public class InventoryAbilityItemTargetScreenTests
{
    private readonly RottingFeastAbility _ability = new RottingFeastAbility();
    private readonly Item _apple = DemoItemFactory.Create(typeof(Apple));
    private readonly Item _secondApple = DemoItemFactory.Create(typeof(Apple));
    private readonly Item _sword = DemoItemFactory.Create(typeof(LongSword));
    private readonly RootScreen _root;
    private readonly InventoryAbilityItemTargetScreen _screen;
    private readonly List<(Item Item, ItemTargetAbility Ability)> _casts = new List<(Item, ItemTargetAbility)>();

    public InventoryAbilityItemTargetScreenTests()
    {
        World world = new TestWorldBuilder().Build();
        world.Players[0].AddItem(_apple);
        world.Players[0].AddItem(_secondApple);
        world.Players[0].AddItem(_sword);
        _root = GameScreens.Create(world);
        _screen = _root.InventoryAbilityItemTargetScreen;
        _screen.SetOwner(world.Players[0], _ability);
        _root.SetActiveScreen(_screen);
        _screen.OnCastOnItemSignal += (item, ability) => _casts.Add((item, ability));
    }

    private bool Press(Keys key)
    {
        return _screen.ProcessKeyboard(KeyboardInput.Press(key));
    }

    [Fact]
    public void SetOwner_ListsOnlyTheItemsTheAbilityCanTarget()
    {
        List<string> lines = ScreenText.Lines(_screen);

        Assert.Contains(lines, x => x.Contains("Apple"));
        Assert.DoesNotContain(lines, x => x.Contains("Long Sword"));
    }

    [Fact]
    public void Selections_ShowTheirDetails()
    {
        _screen.OnSelectedItemsUpdated(new List<ItemStack>(), new List<Item> { _apple });
        Assert.Contains("[F] Cast on item", ScreenText.Lines(_screen));

        _screen.OnSelectedItemsUpdated(new List<ItemStack> { new ItemStack(_apple) }, new List<Item>());
        Assert.Contains("[F] Cast on item", ScreenText.Lines(_screen));

        ItemStack stack = new ItemStack(_apple);
        stack.AddItem(_secondApple);
        _screen.OnSelectedItemsUpdated(new List<ItemStack> { stack }, new List<Item>());
        _screen.OnSelectedItemsUpdated(new List<ItemStack>(), new List<Item> { _apple, _secondApple });
        Assert.Contains("2 Items selected", ScreenText.Lines(_screen));

        _screen.OnSelectedItemsUpdated(new List<ItemStack>(), new List<Item>());
        Assert.Contains("No Item selected", ScreenText.Lines(_screen));
    }

    [Fact]
    public void F_WithOneItemSelected_RaisesTheCast()
    {
        _screen.OnSelectedItemsUpdated(new List<ItemStack>(), new List<Item> { _apple });

        Assert.True(Press(Keys.F));

        Assert.Equal(new[] { ((Item)_apple, (ItemTargetAbility)_ability) }, _casts);
    }

    [Fact]
    public void F_WithoutExactlyOneItem_IsNotHandled()
    {
        Assert.False(Press(Keys.F));

        _screen.OnSelectedItemsUpdated(new List<ItemStack>(), new List<Item> { _apple, _secondApple });
        Assert.False(Press(Keys.F));

        Assert.Empty(_casts);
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

    [Theory]
    [InlineData(Keys.I)]
    [InlineData(Keys.Escape)]
    public void CloseKeys_ReturnToTheMainScreen(Keys key)
    {
        Assert.True(Press(key));

        Assert.Same(_root.MainScreen, _root.ActiveScreen);
    }

    [Fact]
    public void Reopened_AfterSelectingAnItem_HasNothingSelected()
    {
        InventoryListScreen list = _screen.ContainedScreen.Children.OfType<InventoryListScreen>().Single();
        ListSurfaces.ToggleRow(list, 0);
        list.SelectVisibleRow(1);

        _screen.SetOwner(_root.Session.Hero, _ability);

        Assert.False(Press(Keys.F));
        Assert.Empty(_casts);
    }

    [Fact]
    public void Refresh_WhenTheTargetIsGone_CannotCastOnIt()
    {
        InventoryListScreen list = _screen.ContainedScreen.Children.OfType<InventoryListScreen>().Single();
        ListSurfaces.ToggleRow(list, 0);
        list.SelectVisibleRow(1);

        _root.Session.Hero.RemoveItem(_apple);
        _root.MainScreen.UpdateUI();

        Assert.False(Press(Keys.F));
        Assert.Empty(_casts);
    }
}
