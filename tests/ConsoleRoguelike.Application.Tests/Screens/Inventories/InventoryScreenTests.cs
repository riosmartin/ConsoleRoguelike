using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Inventories;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Combat.OnHitEffects;
using ConsoleRoguelike.Demo.Items.Instances.Armor.Light;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Items.Instances.Jewelries;
using ConsoleRoguelike.Demo.Items.Instances.Potions;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Crossbows;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Bows;
using ConsoleRoguelike.Demo.Items.Instances.Ammunition;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Screens.Inventories;

[Collection(SadConsoleCollection.Name)]
public class InventoryScreenTests
{
    private readonly World _world;
    private readonly RootScreen _root;
    private readonly InventoryScreen _screen;
    private readonly Item _firstApple = DemoItemFactory.Create(typeof(Apple));
    private readonly Item _secondApple = DemoItemFactory.Create(typeof(Apple));
    private readonly Item _sword = DemoItemFactory.Create(typeof(LongSword));

    public InventoryScreenTests()
    {
        _world = new TestWorldBuilder().Build();
        _world.Players[0].AddItem(_firstApple);
        _world.Players[0].AddItem(_secondApple);
        _world.Players[0].AddItem(_sword);
        _root = GameScreens.Create(_world);
        _root.OpenInventory();
        _screen = _root.InventoryScreen;
    }

    private void Select(params Item[] items)
    {
        _screen.OnSelectedItemsUpdated(new List<ItemStack>(), items.ToList());
    }

    private bool Press(params Keys[] keys)
    {
        return _screen.ProcessKeyboard(KeyboardInput.Press(keys));
    }

    private void SelectRowOf(Item item)
    {
        List<Type> stacks = _world.Players[0].GetItems().Select(x => x.GetType()).Distinct().ToList();
        _screen.ContainedScreen.Children.OfType<InventoryListScreen>().Single().SelectVisibleRow(stacks.IndexOf(item.GetType()));
    }

    [Fact]
    public void SetOwner_ListsTheOwnerItemsGroupedByType()
    {
        List<string> lines = ScreenText.Lines(_screen);

        Assert.Contains(lines, x => x.Contains("Apple") && x.Contains("x2") || x.Contains("Apple"));
        Assert.Contains(lines, x => x.Contains("Long Sword"));
        Assert.Contains(lines, x => x.Contains("Carrying 3 Items"));
    }

    [Fact]
    public void MouseWheel_ScrollsTheInventory()
    {
        InventoryListScreen list = _screen.ContainedScreen.Children.OfType<InventoryListScreen>().Single();
        for (int i = 0; i < list.Height; i++)
            _world.Players[0].AddItem(DemoItemFactory.Create(typeof(Apple)));
        _root.OpenInventory();
        ListSurfaces.ToggleRow(list, 0);
        IScreenSurface contents = ListSurfaces.Contents(list);
        string FirstRow() => contents.Surface.GetString(0, 0, contents.Surface.Width);
        string initial = FirstRow();

        MouseInput.Scroll(_root, contents, new Point(4, 1), -120);
        Assert.NotEqual(initial, FirstRow());

        MouseInput.Scroll(_root, contents, new Point(4, 1), 120);
        Assert.Equal(initial, FirstRow());
    }

    [Fact]
    public void MouseWheel_ScrollsLongDetailsAndKeepsPositionWhenSelectionRefreshes()
    {
        Item crossbow = DemoItemFactory.Create(typeof(HandCrossbow));
        for (int i = 0; i < 20; i++)
            ((Equipment)crossbow).AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 1));
        _world.Players[0].AddItem(crossbow);
        _root.OpenInventory();
        SelectRowOf(crossbow);
        var details = _screen.ContainedScreen.Children.OfType<ListDetailsScreen<ItemStack, Item>>().Single();
        ScreenSurface contents = details.ContainedScreen;
        Assert.True(contents.Height > contents.ViewHeight);
        int maximum = contents.Height - contents.ViewHeight;

        MouseInput.Scroll(_root, contents, new Point(4, 1), -120);
        Assert.Equal(1, contents.ViewPosition.Y);
        _screen.RefreshItems();
        Assert.Equal(1, contents.ViewPosition.Y);

        int scrollbarX = details.Width - 2;
        int thumbY = Enumerable.Range(1, contents.ViewHeight).First(y => details.Surface[scrollbarX, y].Glyph == 219);
        MouseInput.Drag(_root, details, new Point(scrollbarX, thumbY), new Point(scrollbarX, details.Height - 2));
        Assert.Equal(maximum, contents.ViewPosition.Y);
        MouseInput.Scroll(_root, contents, new Point(4, 1), 120);
        Assert.Equal(maximum - 1, contents.ViewPosition.Y);

        SelectRowOf(_firstApple);
        Assert.Equal(0, contents.ViewPosition.Y);
        Assert.Equal(contents.ViewHeight, contents.Height);
    }

    [Fact]
    public void NoSelection_ShowsTheEmptyDetails()
    {
        Select();

        Assert.Contains("No Item selected", ScreenText.Lines(_screen));
    }

    [Fact]
    public void SelectingOneItem_ShowsItsDetailsAndActions()
    {
        Select(_sword);

        List<string> lines = ScreenText.Lines(_screen);
        Assert.Contains(lines, x => x.Contains("Long Sword"));
        Assert.Contains("[Melee]", lines);
        Assert.Contains("[E] Equip: Main Hand", lines);
        Assert.Contains("[Shift+E] Equip: Off Hand", lines);
        Assert.Contains("[G] Drop", lines);
    }

    [Fact]
    public void RangedWeaponDetails_ShowCompatibleAmmunitionAndRange()
    {
        Item bow = DemoItemFactory.Create(typeof(LongBow), condition: 0, quality: 0);
        PlayerCharacter hero = _world.Players[0];
        hero.AddItem(bow);
        hero.AddItem(DemoItemFactory.Create(typeof(Arrow)));
        hero.AddItem(DemoItemFactory.Create(typeof(Arrow)));
        hero.AddItem(DemoItemFactory.Create(typeof(Bolt)));
        _root.OpenInventory();
        Select(bow);

        List<string> lines = ScreenText.Lines(_screen);
        Assert.Contains(lines, x => x.Contains("2 Arrows"));
        Assert.Contains("[Ranged]", lines);
        Assert.Contains("Damage: 46", lines);
        Assert.Contains("Range: 8", lines);
        Assert.Contains("Ammo: Arrow (2 available)", lines);
    }

    [Fact]
    public void SelectingAStack_ShowsItsDetails()
    {
        ItemStack stack = new ItemStack(_firstApple);
        stack.AddItem(_secondApple);

        _screen.OnSelectedItemsUpdated(new List<ItemStack> { stack }, new List<Item>());

        Assert.Contains("[G] Drop All", ScreenText.Lines(_screen));
    }

    [Fact]
    public void SelectingAStackOfOne_ShowsThatItemDetails()
    {
        _screen.OnSelectedItemsUpdated(new List<ItemStack> { new ItemStack(_sword) }, new List<Item>());

        Assert.Contains("[E] Equip: Main Hand", ScreenText.Lines(_screen));
    }

    [Fact]
    public void SelectingSeveralItems_ShowsTheMultipleSelectionDetails()
    {
        Select(_sword, _firstApple);

        Assert.Contains("2 Items selected", ScreenText.Lines(_screen));
        Assert.Contains("[G] Drop All", ScreenText.Lines(_screen));
    }

    [Fact]
    public void G_WithASelection_QueuesDroppingItAndCloses()
    {
        Select(_sword, _firstApple);

        Assert.True(Press(Keys.G));

        Assert.Equal(new[] { _sword, _firstApple }, Assert.IsType<DropItemsAction>(_world.Players[0].GetAction(_world)).Items);
        Assert.Same(_root.MainScreen, _root.ActiveScreen);
    }

    [Fact]
    public void G_WithoutSelection_DoesNothing()
    {
        Assert.False(Press(Keys.G));

        Assert.Null(_world.Players[0].GetAction(_world));
        Assert.Same(_screen, _root.ActiveScreen);
    }

    [Fact]
    public void E_OnUnequippedEquipment_QueuesEquippingItInItsFirstSlot()
    {
        Select(_sword);

        Assert.True(Press(Keys.E));

        EquipItemAction equip = Assert.IsType<EquipItemAction>(_world.Players[0].GetAction(_world));
        Assert.Same(_sword, equip.Item);
        Assert.Equal(BodyPart.MainHand, equip.BodyPart);
        Assert.Same(_root.MainScreen, _root.ActiveScreen);
    }

    [Fact]
    public void SelectingUsableItems_ShowsHowTheyAreUsed()
    {
        Select(_firstApple);
        Assert.Contains("[F] Use on self", ScreenText.Lines(_screen));

        Item wand = DemoItemFactory.Create(typeof(ConsoleRoguelike.Demo.Items.Instances.Wands.SparkWand));
        _world.Players[0].AddItem(wand);
        Select(wand);
        Assert.Contains("[F] Use on tile", ScreenText.Lines(_screen));
    }

    [Fact]
    public void SelectingEquippedEquipment_OffersToUnequipIt()
    {
        _world.Players[0].EquipItem(_sword, BodyPart.MainHand, new EventBag());

        Select(_sword);

        Assert.Contains("[E] Unequip", ScreenText.Lines(_screen));
    }

    [Fact]
    public void E_OnEquipmentInItsFirstSlot_QueuesUnequippingIt()
    {
        _world.Players[0].EquipItem(_sword, BodyPart.MainHand, new EventBag());
        Select(_sword);

        Assert.True(Press(Keys.E));

        Assert.Equal(BodyPart.MainHand, Assert.IsType<UnequipItemAction>(_world.Players[0].GetAction(_world)).BodyPart);
    }

    [Fact]
    public void E_OnAnItemThatIsNotEquipment_DoesNothing()
    {
        Select(_firstApple);

        Assert.False(Press(Keys.E));
        Assert.Null(_world.Players[0].GetAction(_world));
    }

    [Fact]
    public void F_OnAnItemUsableOnSelf_QueuesUsingItAndCloses()
    {
        Select(_firstApple);

        Assert.True(Press(Keys.F));

        Assert.Same(_firstApple, Assert.IsType<UseItemOnSelfAction>(_world.Players[0].GetAction(_world)).Item);
        Assert.Same(_root.MainScreen, _root.ActiveScreen);
    }

    [Fact]
    public void F_OnSeveralItemsOrAnUnusableItem_DoesNothing()
    {
        Select(_firstApple, _secondApple);
        Assert.False(Press(Keys.F));

        Select(_sword);
        Assert.False(Press(Keys.F));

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
        Assert.Same(_screen, _root.ActiveScreen);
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
    public void UnboundKey_IsNotHandled()
    {
        Assert.False(Press(Keys.Z));
    }

    [Fact]
    public void SelectingArmor_ShowsItsDefense()
    {
        Item vest = DemoItemFactory.Create(typeof(Vest));
        _world.Players[0].AddItem(vest);

        Select(vest);

        Assert.Contains("[Defense]", ScreenText.Lines(_screen));
    }

    [Fact]
    public void SelectingEquipmentWithBonuses_ListsThem()
    {
        ((Equipment)_sword).AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 2));

        Select(_sword);

        Assert.Contains(ScreenText.Lines(_screen), x => x.Contains("Dodge"));
    }

    [Fact]
    public void SelectingAWeaponWithOnHitEffects_ListsThem()
    {
        ((MeleeWeapon)_sword).AddOnHitEffect(new DealDamageOnHitEffect(DamageType.Magical, 5));

        Select(_sword);

        Assert.Contains("<On Hit>", ScreenText.Lines(_screen));
    }

    [Fact]
    public void ExpandingAStack_ShowsEachItemWithItsColumns()
    {
        ConsoleRoguelike.Application.Screens.Inventories.InventoryListScreen list = _screen.ContainedScreen.Children.OfType<ConsoleRoguelike.Application.Screens.Inventories.InventoryListScreen>().Single();
        int applesBefore = ScreenText.Lines(list).Count(x => x.Contains("Apple"));

        ListSurfaces.ToggleRow(list, 0);

        Assert.Equal(applesBefore + 2, ScreenText.Lines(list).Count(x => x.Contains("Apple")));
    }

    [Fact]
    public void Reopened_AfterUsingTheSelectedItem_CannotUseItAgain()
    {
        Item potion = DemoItemFactory.Create(typeof(RedPotion));
        _world.Players[0].AddItem(potion);
        _root.OpenInventory();
        SelectRowOf(potion);
        Press(Keys.F);
        GameLoop.Settle(_root);

        _root.OpenInventory();

        Assert.False(Press(Keys.F));
        Assert.Null(_world.Players[0].GetAction(_world));
        Assert.Contains("No Item selected", ScreenText.Lines(_screen));
    }

    [Fact]
    public void Reopened_AfterDroppingTheSelectedItem_CannotEquipIt()
    {
        SelectRowOf(_sword);
        Press(Keys.G);
        GameLoop.Settle(_root);

        _root.OpenInventory();

        Assert.False(Press(Keys.E));
        Assert.Null(_world.Players[0].GetAction(_world));
    }

    [Fact]
    public void Refresh_WhenTheSelectedItemIsGone_ClearsItAndListsTheOthers()
    {
        SelectRowOf(_sword);

        _world.Players[0].RemoveItem(_sword);
        _root.MainScreen.UpdateUI();

        Assert.False(Press(Keys.E));
        Assert.DoesNotContain(ScreenText.Lines(_screen), x => x.Contains("Long Sword"));
        Assert.Same(_screen, _root.ActiveScreen);
    }

    [Fact]
    public void Refresh_WhenOtherItemsChange_KeepsTheSelectionAndTheExpandedStacks()
    {
        InventoryListScreen list = _screen.ContainedScreen.Children.OfType<InventoryListScreen>().Single();
        ListSurfaces.ToggleRow(list, 0);
        list.SelectVisibleRow(2);

        _world.Players[0].AddItem(DemoItemFactory.Create(typeof(Vest)));
        _root.MainScreen.UpdateUI();

        Assert.Single(list.ExpandedParents);
        Assert.Contains(ScreenText.Lines(_screen), x => x.Contains("Vest"));
        Assert.True(Press(Keys.F));
        Assert.Same(_secondApple, Assert.IsType<UseItemOnSelfAction>(_world.Players[0].GetAction(_world)).Item);
    }

    [Fact]
    public void Refresh_WhileTheEventsOfTheChangeArePresented_DoesNotOfferTheUsedItem()
    {
        Item potion = DemoItemFactory.Create(typeof(RedPotion));
        _world.Players[0].AddItem(potion);
        _root.OpenInventory();
        SelectRowOf(potion);
        Press(Keys.F);
        //Opened again and selected before the world was updated, as while waiting for the server.
        _root.OpenInventory();
        SelectRowOf(potion);

        _root.MainScreen.Update(TimeSpan.FromMilliseconds(16));

        Assert.True(_root.EventPresentationEngine.IsPresenting);
        Assert.False(Press(Keys.F));
    }

    private Item SelectEquipment(Type type, BodyPart? equippedIn)
    {
        Item item = DemoItemFactory.Create(type);
        _world.Players[0].AddItem(item);
        if (equippedIn is not null)
            _world.Players[0].EquipItem(item, equippedIn.Value, new EventBag());
        Select(item);
        return item;
    }

    [Theory]
    //Two slots: not equipped, in the first and in the second.
    [InlineData(typeof(LongSword), null, false, BodyPart.MainHand, true)]
    [InlineData(typeof(LongSword), null, true, BodyPart.OffHand, true)]
    [InlineData(typeof(LongSword), BodyPart.MainHand, false, BodyPart.MainHand, false)]
    [InlineData(typeof(LongSword), BodyPart.MainHand, true, BodyPart.OffHand, true)]
    [InlineData(typeof(LongSword), BodyPart.OffHand, false, BodyPart.MainHand, true)]
    [InlineData(typeof(LongSword), BodyPart.OffHand, true, BodyPart.OffHand, false)]
    [InlineData(typeof(Ring), null, false, BodyPart.LeftFinger, true)]
    [InlineData(typeof(Ring), null, true, BodyPart.RightFinger, true)]
    [InlineData(typeof(Ring), BodyPart.LeftFinger, false, BodyPart.LeftFinger, false)]
    [InlineData(typeof(Ring), BodyPart.LeftFinger, true, BodyPart.RightFinger, true)]
    [InlineData(typeof(Ring), BodyPart.RightFinger, false, BodyPart.LeftFinger, true)]
    [InlineData(typeof(Ring), BodyPart.RightFinger, true, BodyPart.RightFinger, false)]
    //One slot, and two-handed.
    [InlineData(typeof(Vest), null, false, BodyPart.Chest, true)]
    [InlineData(typeof(Vest), BodyPart.Chest, false, BodyPart.Chest, false)]
    [InlineData(typeof(Claymore), null, false, BodyPart.MainHand, true)]
    [InlineData(typeof(Claymore), BodyPart.MainHand, false, BodyPart.MainHand, false)]
    public void EAndShiftE_EquipMoveOrUnequipInTheSlotOfTheirKey(Type type, BodyPart? equippedIn, bool shift, BodyPart slot, bool equips)
    {
        Item item = SelectEquipment(type, equippedIn);

        Assert.True(shift ? Press(Keys.LeftShift, Keys.E) : Press(Keys.E));

        CharacterAction action = _world.Players[0].GetAction(_world);
        if (equips)
        {
            EquipItemAction equip = Assert.IsType<EquipItemAction>(action);
            Assert.Same(item, equip.Item);
            Assert.Equal(slot, equip.BodyPart);
        }
        else
        {
            Assert.Equal(slot, Assert.IsType<UnequipItemAction>(action).BodyPart);
        }
        Assert.Same(_root.MainScreen, _root.ActiveScreen);
    }

    [Fact]
    public void RightShift_WorksAsTheLeftOne()
    {
        SelectEquipment(typeof(LongSword), null);

        Assert.True(Press(Keys.RightShift, Keys.E));

        Assert.Equal(BodyPart.OffHand, Assert.IsType<EquipItemAction>(_world.Players[0].GetAction(_world)).BodyPart);
    }

    [Theory]
    [InlineData(typeof(Vest), null)]
    [InlineData(typeof(Vest), BodyPart.Chest)]
    [InlineData(typeof(Claymore), null)]
    [InlineData(typeof(Claymore), BodyPart.MainHand)]
    [InlineData(typeof(HandCrossbow), null)]
    public void ShiftE_WithoutASecondSlot_DoesNothing(Type type, BodyPart? equippedIn)
    {
        SelectEquipment(type, equippedIn);

        Assert.False(Press(Keys.LeftShift, Keys.E));

        Assert.Null(_world.Players[0].GetAction(_world));
        Assert.Same(_screen, _root.ActiveScreen);
    }

    [Theory]
    [InlineData(typeof(Ring), null, "[E] Equip: Left Finger", "[Shift+E] Equip: Right Finger")]
    [InlineData(typeof(LongSword), BodyPart.MainHand, "[E] Unequip", "[Shift+E] Move: Off Hand")]
    [InlineData(typeof(LongSword), BodyPart.OffHand, "[E] Move: Main Hand", "[Shift+E] Unequip")]
    [InlineData(typeof(Vest), null, "[E] Equip", null)]
    [InlineData(typeof(Vest), BodyPart.Chest, "[E] Unequip", null)]
    [InlineData(typeof(HandCrossbow), null, "[E] Equip", null)]
    [InlineData(typeof(Claymore), null, "[E] Equip: Both hands", null)]
    [InlineData(typeof(Claymore), BodyPart.MainHand, "[E] Unequip", null)]
    public void SelectingEquipment_ShowsWhatEachKeyDoes(Type type, BodyPart? equippedIn, string first, string second)
    {
        SelectEquipment(type, equippedIn);

        List<string> lines = ScreenText.Lines(_screen).ToList();
        Assert.Contains(first, lines);
        if (second is null)
            Assert.DoesNotContain(lines, x => x.Contains("Shift+E"));
        else
            Assert.Contains(second, lines);
    }

    [Fact]
    public void SelectingATwoHandedWeapon_SaysSoInsteadOfItsSlot()
    {
        SelectEquipment(typeof(Claymore), null);

        List<string> lines = ScreenText.Lines(_screen).ToList();
        Assert.Contains("[Two-handed]", lines);
        Assert.DoesNotContain(lines, x => x.Contains("Can be Equipped"));
    }

    [Fact]
    public void ShiftE_OnASecondRing_FillsTheOtherFinger()
    {
        PlayerCharacter hero = _world.Players[0];
        Item first = DemoItemFactory.Create(typeof(Ring));
        hero.AddItem(first);
        hero.EquipItem(first, BodyPart.LeftFinger, new EventBag());
        Item second = SelectEquipment(typeof(Ring), null);

        Press(Keys.LeftShift, Keys.E);
        GameLoop.Settle(_root);

        Assert.Same(first, hero.GetEquipment(BodyPart.LeftFinger));
        Assert.Same(second, hero.GetEquipment(BodyPart.RightFinger));
    }
}
