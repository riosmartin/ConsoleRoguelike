using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Characters.Announcements;
using ConsoleRoguelike.Demo.Combat.OnHitEffects;
using ConsoleRoguelike.Demo.Events;
using ConsoleRoguelike.Demo.Inhabitants.Signposts;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Enchantments;
using ConsoleRoguelike.Demo.Items.Events;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.Demo.Items.Instances.Armor.Light;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Items.Instances.Potions;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Skills.Abilities.Events;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Conversations;

namespace ConsoleRoguelike.Application.Tests.EventPresentation.Presenters;

/// <summary>
/// What every event presenter shows: its log message (only for events that concern the hero)
/// or its change to the map screen.
/// </summary>
[Collection(SadConsoleCollection.Name)]
public class EventPresentersTests
{
    private readonly Citizen _citizen = new Citizen(Guid.NewGuid(), "Bob");
    private readonly Citizen _farCitizen = new Citizen(Guid.NewGuid(), "Far");
    private readonly RootScreen _root;
    private readonly Character _hero;
    private readonly Item _apple = DemoItemFactory.Create(typeof(Apple));
    private readonly Item _sword = DemoItemFactory.Create(typeof(LongSword));

    public EventPresentersTests()
    {
        _root = GameScreens.Create(new TestWorldBuilder().WithInhabitant(_citizen, new Point(6, 5)).WithInhabitant(_farCitizen, new Point(190, 55)).Build());
        _hero = _root.Session.Hero;
    }

    private string Present(Event evt)
    {
        EventBag bag = new EventBag();
        bag.AddEvent(evt);
        _root.EventPresentationEngine.AddEvents(bag);
        _root.EventPresentationEngine.Update(TimeSpan.FromMilliseconds(16), true);
        Assert.False(_root.EventPresentationEngine.IsPresenting);
        return GameScreens.LogText(_root);
    }

    //For what takes some frames, as an animation.
    private string PresentWhole(Event evt)
    {
        EventBag bag = new EventBag();
        bag.AddEvent(evt);
        _root.EventPresentationEngine.AddEvents(bag);
        GameLoop.Settle(_root);
        return GameScreens.LogText(_root);
    }

    private List<Item> Items(int count)
    {
        return Enumerable.Range(0, count).Select(_ => DemoItemFactory.Create(typeof(Apple))).ToList();
    }

    [Fact]
    public void BoughtItems_LogsTheItemOrTheItemCountAndThePrice()
    {
        Assert.Contains("You bought an", Present(new CharacterBoughtItemsEvent(_hero, new List<Item> { _apple }, 20)));
        Assert.Contains("Apple for $20", GameScreens.LogText(_root));
        Assert.Contains("You bought 2 items for $40", Present(new CharacterBoughtItemsEvent(_hero, Items(2), 40)));
    }

    [Theory]
    [InlineData(typeof(LongSword), Material.Steel, null, "You picked up a ", "Steel Long Sword")]
    [InlineData(typeof(LongSword), Material.Iron, null, "You picked up an ", "Iron Long Sword")]
    [InlineData(typeof(LongSword), Material.Iron, typeof(GildedEnchantment), "You picked up a ", "Gilded Iron Long Sword")]
    [InlineData(typeof(Gloves), Material.Steel, null, "You picked up ", "Cloth Gloves")]
    public void ItemMessages_UseTheArticleOfTheFullName(Type itemType, Material material, Type enchantmentType, string expectedStart, string expectedName)
    {
        Item item = DemoItemFactory.Create(itemType, material: material, fabric: Fabric.Cloth);
        if (enchantmentType is not null)
            item.SetEnchantment((ItemEnchantment)Activator.CreateInstance(enchantmentType));

        //The symbol of the category is read from the screen as a space.
        Assert.Contains($"{expectedStart}  {expectedName}", Present(new CharacterLootedItemsFromTileEvent(_hero, new List<Item> { item })));
    }

    [Fact]
    public void SoldItems_LogsTheItemOrTheItemCountAndThePrice()
    {
        Assert.Contains("Apple for $3", Present(new CharacterSoldItemsEvent(_hero, new List<Item> { _apple }, 3)));
        Assert.Contains("You sold 3 items for $9", Present(new CharacterSoldItemsEvent(_hero, Items(3), 9)));
    }

    [Fact]
    public void SkillLevelChanged_LogsOnlyTheHerosLevelUp()
    {
        Assert.DoesNotContain("reached level", Present(new CharacterBaseSkillLevelChangedEvent(_citizen, CharacterSkill.Swords, 5)));
        Assert.Contains("Your Swords skill reached level 5", Present(new CharacterBaseSkillLevelChangedEvent(_hero, CharacterSkill.Swords, 5)));
    }

    [Fact]
    public void CharacterBecameHostile_LogsItOnlyWhenItIsHostileToTheHero()
    {
        Assert.DoesNotContain("hostile", Present(new CharacterBecameHostileEvent(_citizen, _farCitizen)));
        Assert.DoesNotContain("hostile", Present(new CharacterBecameHostileEvent(_hero, _citizen)));
        Assert.Contains("Citizen Bob is now hostile to you!", Present(new CharacterBecameHostileEvent(_citizen, _hero)));
    }

    [Fact]
    public void AttackingAGuard_LogsTheHostilityOfTheGuardsOnlyOnce()
    {
        Guard guard = new Guard(Guid.NewGuid(), "Tom");
        RootScreen root = GameScreens.Create(new TestWorldBuilder().WithHeroAt(new Point(5, 5)).WithInhabitant(guard, new Point(6, 5)).Build());
        EventBag bag = new EventBag();

        guard.ReceiveAttack(new Attack(root.Session.Hero, AttackType.Melee, DamageType.True, 1, 100, 0, null), root.World, bag);
        root.EventPresentationEngine.AddEvents(bag);
        root.EventPresentationEngine.Update(TimeSpan.FromMilliseconds(16), true);

        Assert.Single(ScreenText.Lines(root.MainScreen.LogScreen), x => x.Contains("hostile"));
        Assert.Contains("The guards are now hostile to you!", GameScreens.LogText(root));
    }

    [Fact]
    public void FactionBecameHostile_LogsThatTheGuardsAreHostileToTheHero()
    {
        Assert.DoesNotContain("hostile", Present(new FactionBecameHostileEvent(CharacterFaction.Criminal, CharacterFaction.Player)));
        Assert.DoesNotContain("hostile", Present(new FactionBecameHostileEvent(CharacterFaction.Citizen, CharacterFaction.Criminal)));
        Assert.Contains("The guards are now hostile to you!", Present(new FactionBecameHostileEvent(CharacterFaction.Citizen, CharacterFaction.Player)));
    }

    [Fact]
    public void DroppedItems_LogsTheItemOrTheItemCount()
    {
        Assert.Contains("You dropped an", Present(new CharacterDroppedItemsEvent(_hero, new List<Item> { _apple }, new Point(5, 5))));
        Assert.Contains("You dropped 2 items", Present(new CharacterDroppedItemsEvent(_hero, Items(2), new Point(5, 5))));
    }

    [Fact]
    public void LootedItems_LogsTheItemOrTheItemCount()
    {
        Assert.Contains("You picked up an", Present(new CharacterLootedItemsFromTileEvent(_hero, new List<Item> { _apple })));
        Assert.Contains("You picked up 4 items", Present(new CharacterLootedItemsFromTileEvent(_hero, Items(4))));
    }

    [Fact]
    public void StoleItems_LogsTheItemsAndTheVictim()
    {
        Assert.Contains("You stole an", Present(new CharacterStoleItemsEvent(_hero, _citizen, new List<Item> { _apple })));
        Assert.Contains("You stole 2 items from", Present(new CharacterStoleItemsEvent(_hero, _citizen, Items(2))));
    }

    [Fact]
    public void FailedToStealItems_LogsTheItemsAndTheVictim()
    {
        Assert.Contains("to steal an", Present(new CharacterFailedToStealItemsEvent(_hero, _citizen, new List<Item> { _apple })));
        Assert.Contains("to steal 2 items from", Present(new CharacterFailedToStealItemsEvent(_hero, _citizen, Items(2))));
    }

    [Fact]
    public void FailedToStealItems_ShowsTheFailureWithoutRawColorMarkup()
    {
        string log = Present(new CharacterFailedToStealItemsEvent(_hero, _citizen, new List<Item> { _apple }));

        Assert.Contains("You failed to steal an", log);
        Assert.DoesNotContain("[c:", log);
    }

    [Fact]
    public void EquippedAndUnequippedItem_LogTheItemAndTheBodyPart()
    {
        Assert.Contains("on Main Hand", Present(new CharacterEquippedItemEvent(_hero, _sword, BodyPart.MainHand)));
        Assert.Contains("You equipped", GameScreens.LogText(_root));
        Assert.Contains("off Main Hand", Present(new CharacterUnequippedItemEvent(_hero, _sword, BodyPart.MainHand)));
        Assert.Contains("You unequipped", GameScreens.LogText(_root));
    }

    [Fact]
    public void ReadSignpost_LogsItsText()
    {
        Assert.Contains("The signpost reads :", Present(new CharacterReadSignpostEvent(_hero, new Signpost(Guid.NewGuid(), SignpostMessage.RickardsArmory))));
    }

    [Fact]
    public void EatingAnApple_LogsTheActualFoodRestored()
    {
        PlayerCharacter hero = _root.Session.Hero;
        hero.AddItem(_apple);
        hero.AlterResourceCurrentValue(CharacterResource.Food, -2, new EventBag());

        _root.Session.SubmitAction(new UseItemOnSelfAction((UsableOnSelfItem)_apple));
        GameLoop.Settle(_root);

        Assert.Contains("You ate an Apple and restored 2", GameScreens.LogText(_root));
        Assert.False(hero.HasItem(_apple));
    }

    [Fact]
    public void ConsumingBerriesAndPotions_LogsWhatWasRestored()
    {
        BaseBerry berry = (BaseBerry)DemoItemFactory.Create(typeof(RedBerry));
        BaseManaPotion potion = (BaseManaPotion)DemoItemFactory.Create(typeof(RedPotion));

        Assert.Contains("You ate a Red Berry", Present(new BerryConsumedEvent(_hero, berry, 3, 2, CharacterResource.RedMana)));
        Assert.Contains("and restored 3", GameScreens.LogText(_root));
        Assert.Contains("You drank a Red Potion", Present(new PotionConsumedEvent(_hero, potion, new Dictionary<CharacterResource, int> { { CharacterResource.RedMana, 15 } })));
        Assert.Contains("and restored 15", GameScreens.LogText(_root));
    }

    [Fact]
    public void Drinking_IsLoggedAsDrinking()
    {
        Item beer = DemoItemFactory.Create(typeof(Beer));

        Assert.Contains("You drank a Beer and restored 4", Present(new FoodConsumedEvent(_hero, beer, 4)));
        Assert.Contains("You drank a Beer", Present(new FoodConsumedEvent(_hero, beer, 0)));
        Assert.Contains("drank a Beer and restored 6", Present(new FoodConsumedEvent(_citizen, beer, 6)));
        Assert.Contains("drank a Beer", Present(new FoodConsumedEvent(_citizen, beer, 0)));
        Assert.DoesNotContain("ate a Beer", GameScreens.LogText(_root));
    }

    [Theory]
    [InlineData(typeof(Bread), "You ate Bread and restored 4")]
    [InlineData(typeof(Cheese), "You ate Cheese and restored 4")]
    [InlineData(typeof(CookedMeat), "You ate Cooked Meat and restored 4")]
    [InlineData(typeof(Garlic), "You ate Garlic and restored 4")]
    [InlineData(typeof(Onion), "You ate an Onion and restored 4")]
    public void EatingTheNewFood_IsLoggedWithTheRightArticle(Type type, string expected)
    {
        Assert.Contains(expected, Present(new FoodConsumedEvent(_hero, DemoItemFactory.Create(type), 4)));
    }

    [Fact]
    public void Abilities_LogTheirResult()
    {
        BaseBerry berry = (BaseBerry)DemoItemFactory.Create(typeof(GreenBerry));

        Assert.Contains("You created a Green Berry!", Present(new BerrycraftAbilityEvent(_hero, berry)));
        Assert.Contains("quality by 6!", Present(new MysticAugmentAbilityEvent(_hero, _apple, 6)));
        Assert.Contains("You withered an Apple", Present(new RottingFeastAbilityEvent(_hero, _apple, 12)));
        Assert.Contains("and regained 12", GameScreens.LogText(_root));
        Assert.Contains("You cast Spark on Citizen Bob dealing 7 dmg", Present(new SparkAbilityEvent(_hero, _citizen, new AttackResult(7))));
        Assert.Contains("dealing 7 dmg", GameScreens.LogText(_root));
    }

    [Fact]
    public void OnHitDamage_LogsFromTheHeroPointOfView()
    {
        DealDamageOnHitEffect effect = new DealDamageOnHitEffect(DamageType.Magical, 5);

        Assert.Contains("On Hit :", Present(new DealDamageOnHitEffectEvent(_hero, _citizen, new AttackResult(5), effect)));
        int linesAfterHeroAttack = ScreenText.Lines(_root.MainScreen.LogScreen).Count(x => x.Contains("On Hit :"));
        Present(new DealDamageOnHitEffectEvent(_citizen, _hero, new AttackResult(5), effect));
        Assert.Equal(linesAfterHeroAttack + 1, ScreenText.Lines(_root.MainScreen.LogScreen).Count(x => x.Contains("On Hit :")));
    }

    [Fact]
    public void EventsOfOtherCharacters_AreNotLogged()
    {
        string before = GameScreens.LogText(_root);

        Present(new CharacterBoughtItemsEvent(_citizen, new List<Item> { _apple }, 20));
        Present(new CharacterSoldItemsEvent(_citizen, new List<Item> { _apple }, 3));
        Present(new CharacterDroppedItemsEvent(_citizen, new List<Item> { _apple }, new Point(6, 5)));
        Present(new CharacterLootedItemsFromTileEvent(_citizen, new List<Item> { _apple }));
        Present(new CharacterStoleItemsEvent(_citizen, _farCitizen, new List<Item> { _apple }));
        Present(new CharacterFailedToStealItemsEvent(_citizen, _farCitizen, new List<Item> { _apple }));
        Present(new CharacterEquippedItemEvent(_citizen, _sword, BodyPart.MainHand));
        Present(new CharacterUnequippedItemEvent(_citizen, _sword, BodyPart.MainHand));
        Present(new CharacterReadSignpostEvent(_citizen, new Signpost(Guid.NewGuid(), SignpostMessage.RickardsArmory)));
        Present(new BerryConsumedEvent(_citizen, (BaseBerry)DemoItemFactory.Create(typeof(RedBerry)), 3, 2, CharacterResource.RedMana));
        Present(new PotionConsumedEvent(_citizen, (BaseManaPotion)DemoItemFactory.Create(typeof(RedPotion)), new Dictionary<CharacterResource, int> { { CharacterResource.RedMana, 15 } }));
        Present(new BerrycraftAbilityEvent(_citizen, (BaseBerry)DemoItemFactory.Create(typeof(RedBerry))));
        Present(new MysticAugmentAbilityEvent(_citizen, _apple, 6));
        Present(new RottingFeastAbilityEvent(_citizen, _apple, 12));
        Present(new SparkAbilityEvent(_citizen, _farCitizen, new AttackResult(7)));
        Present(new DealDamageOnHitEffectEvent(_citizen, _farCitizen, new AttackResult(5), new DealDamageOnHitEffect(DamageType.Magical, 5)));

        Assert.Equal(before, GameScreens.LogText(_root));
    }

    [Fact]
    public void MeleeAttack_LogsAttacksByAndOnTheHero()
    {
        int childrenBefore = _root.MainScreen.MapScreen.ContainedScreen.Children.Count;

        Assert.Contains("You attacked Citizen Bob for 4 Damage", PresentWhole(new MeleeAttackEvent(_hero, _citizen, new AttackResult(4))));
        Assert.Contains("Citizen Bob attacked you for 3 Damage", PresentWhole(new MeleeAttackEvent(_citizen, _hero, new AttackResult(3))));
        //The animation was played whole and then taken away.
        Assert.Equal(childrenBefore, _root.MainScreen.MapScreen.ContainedScreen.Children.Count);
    }

    [Theory]
    [InlineData(1, false)]
    [InlineData(2, false)]
    [InlineData(4, false)]
    [InlineData(1, true)]
    [InlineData(2, true)]
    [InlineData(4, true)]
    public void AttackAnimation_UsesTheTargetsMapPositionAndZoom(int zoom, bool ranged)
    {
        var map = _root.MainScreen.MapScreen;
        if (zoom == 1)
            map.ZoomOut();
        else if (zoom == 4)
            map.ZoomIn();

        EventBag bag = new EventBag();
        bag.AddEvent(ranged ? new RangedAttackEvent(_hero, _citizen, new AttackResult(4)) : new MeleeAttackEvent(_hero, _citizen, new AttackResult(4)));
        _root.EventPresentationEngine.AddEvents(bag);
        _root.EventPresentationEngine.Update(TimeSpan.FromMilliseconds(16), true);

        AnimatedScreenObject animation = Assert.Single(map.ContainedScreen.Children.OfType<AnimatedScreenObject>());
        Assert.Equal(map.WorldToScreenPosition(map.GetInhabitantPosition(_citizen)), animation.Position);
        Assert.Equal(map.FontSize * zoom, animation.FontSize);
        GameLoop.Settle(_root);
        Assert.Empty(map.ContainedScreen.Children.OfType<AnimatedScreenObject>());
    }

    [Fact]
    public void AttackAnimation_ExpandsAndFadesWithColorsMatchingTheOutcome()
    {
        foreach (AttackResult result in new[] { new AttackResult(4), AttackResult.Missed, AttackResult.Dodged })
        {
            EventBag bag = new EventBag();
            bag.AddEvent(new RangedAttackEvent(_hero, _citizen, result));
            _root.EventPresentationEngine.AddEvents(bag);
            _root.EventPresentationEngine.Update(TimeSpan.FromMilliseconds(16), true);

            AnimatedScreenObject animation = Assert.Single(_root.MainScreen.MapScreen.ContainedScreen.Children.OfType<AnimatedScreenObject>());
            Assert.Equal(new[] { 250, (int)'*', 15, (int)'*', 250 }, animation.Frames.Select(frame => frame[0].Glyph));
            Assert.All(animation.Frames, frame => Assert.Equal(Color.Transparent, frame[0].Background));
            Assert.Equal(result.Type == AttackResultType.Hit ? Color.Red : Color.LightGray, animation.Frames[1][0].Foreground);
            Assert.Equal(result.Type == AttackResultType.Hit ? Color.DarkRed : Color.DarkGray, animation.Frames[4][0].Foreground);
            GameLoop.Settle(_root);
        }
    }

    [Fact]
    public void RangedProjectile_AnimatesEachCellThenClearsTheGlyph()
    {
        var map = _root.MainScreen.MapScreen;
        Point first = new Point(6, 5);
        Point second = new Point(7, 5);
        EventBag bag = new EventBag();
        bag.AddEvent(new RangedProjectileEvent(_hero, new List<Point> { first, second }, false, false));
        _root.EventPresentationEngine.AddEvents(bag);
        _root.EventPresentationEngine.Update(TimeSpan.FromMilliseconds(16), true);

        ScreenSurface overlay = map.ContainedScreen.Children.OfType<ScreenSurface>().Last();
        Point firstCell = map.WorldToScreenPosition(first);
        Point secondCell = map.WorldToScreenPosition(second);
        Assert.Equal(249, overlay.Surface[firstCell].Glyph);
        _root.EventPresentationEngine.Update(TimeSpan.FromMilliseconds(65), true);
        Assert.Equal(0, overlay.Surface[firstCell].Glyph);
        Assert.Equal(249, overlay.Surface[secondCell].Glyph);
        GameLoop.Settle(_root);
        Assert.Equal(0, overlay.Surface[secondCell].Glyph);
        Assert.Contains("Your shot lands on the ground", GameScreens.LogText(_root));
    }

    [Fact]
    public void RangedProjectile_EntirelyOutsideTheVisibleMapDoesNotDelayPresentation()
    {
        Present(new RangedProjectileEvent(_farCitizen, new List<Point> { new Point(190, 54), new Point(190, 53) }, false, false));
    }

    [Fact]
    public void RangedAttack_LogsHitsMissesDodgesAndCriticalHits()
    {
        Assert.Contains("You shot Citizen Bob for 4 Damage", PresentWhole(new RangedAttackEvent(_hero, _citizen, new AttackResult(4))));
        Assert.Contains("You missed Citizen Bob", PresentWhole(new RangedAttackEvent(_hero, _citizen, AttackResult.Missed)));
        Assert.Contains("You dodged the attack from Citizen Bob", PresentWhole(new RangedAttackEvent(_citizen, _hero, AttackResult.Dodged)));
        Assert.Contains("Critical hit on Citizen Bob for 6 Damage", PresentWhole(new RangedAttackEvent(_hero, _citizen, new AttackResult(AttackResultType.Hit, 6, true))));
    }

    [Fact]
    public void CombatMessages_AboutAnAnimal_UseTheNameOfItsKind()
    {
        GiantRat rat = new GiantRat(Guid.NewGuid());
        RootScreen root = GameScreens.Create(new TestWorldBuilder().WithHeroAt(new Point(5, 5)).WithInhabitant(rat, new Point(8, 5)).Build());
        EventBag bag = new EventBag();
        bag.AddEvent(new MeleeAttackEvent(root.Session.Hero, rat, new AttackResult(4)));
        bag.AddEvent(new MeleeAttackEvent(rat, root.Session.Hero, new AttackResult(5)));
        bag.AddEvent(new SparkAbilityEvent(root.Session.Hero, rat, new AttackResult(6)));
        bag.AddEvent(new CharacterBecameHostileEvent(rat, root.Session.Hero));
        bag.AddEvent(new CharacterDiedEvent(rat));

        //The attacks' animations take some frames.
        root.EventPresentationEngine.AddEvents(bag);
        GameLoop.Settle(root);

        string log = GameScreens.LogText(root);
        Assert.Contains("You attacked Giant Rat for 4 Damage", log);
        Assert.Contains("Giant Rat attacked you for 5 Damage", log);
        Assert.Contains("You cast Spark on Giant Rat dealing 6 dmg", log);
        Assert.Contains("Giant Rat is now hostile to you!", log);
        Assert.Contains("Giant Rat died!", log);
    }

    [Fact]
    public void MeleeAttack_OnATargetOutOfTheScreen_IsNotLogged()
    {
        string before = GameScreens.LogText(_root);

        Present(new MeleeAttackEvent(_hero, _farCitizen, new AttackResult(4)));

        Assert.Equal(before, GameScreens.LogText(_root));
    }

    [Fact]
    public void CharacterDied_LogsItAndRemovesItFromTheMapScreen()
    {
        Assert.Contains("Citizen Bob died!", Present(new CharacterDiedEvent(_citizen)));

        Assert.Throws<KeyNotFoundException>(() => _root.MainScreen.MapScreen.GetInhabitantPosition(_citizen));
    }

    [Fact]
    public void HeadstoneRaised_AddsItToTheMapScreen()
    {
        Headstone headstone = new Headstone(Guid.NewGuid(), new Hero(Guid.NewGuid(), "Friend", 100));

        Present(new HeadstoneRaisedEvent(headstone, new Point(7, 5)));

        Assert.Equal(new Point(7, 5), _root.MainScreen.MapScreen.GetInhabitantPosition(headstone));
    }

    [Fact]
    public void PlayerCharacterResurrected_ReplacesTheHeadstoneWithThePlayerAndLogsIt()
    {
        Hero friend = new Hero(Guid.NewGuid(), "Friend", 100);
        Headstone headstone = new Headstone(Guid.NewGuid(), friend);
        Present(new HeadstoneRaisedEvent(headstone, new Point(7, 5)));

        string log = Present(new PlayerCharacterResurrectedEvent(_hero, friend, headstone, new Point(7, 5)));

        Assert.False(_root.MainScreen.MapScreen.InhabitantExists(headstone));
        Assert.Equal(new Point(7, 5), _root.MainScreen.MapScreen.GetInhabitantPosition(friend));
        Assert.Contains("resurrected Hero Friend!", log);
    }

    [Fact]
    public void PlayerCharacterDied_WhileOtherPlayersLive_TellsTheHeroItCanBeResurrected()
    {
        Assert.Contains("Another player can resurrect you", Present(new PlayerCharacterDiedEvent((PlayerCharacter)_hero)));
        Assert.Same(_root.MainScreen, _root.ActiveScreen);
    }

    [Fact]
    public void PlayerCharacterDied_OfAnotherPlayer_IsNotLogged()
    {
        Assert.DoesNotContain("resurrect", Present(new PlayerCharacterDiedEvent(new Hero(Guid.NewGuid(), "Friend", 100))));
        Assert.Same(_root.MainScreen, _root.ActiveScreen);
    }

    [Fact]
    public void AllPlayersDied_ShowsTheGameOverScreen()
    {
        Present(new AllPlayersDiedEvent());

        Assert.Same(_root.GameOverScreen, _root.ActiveScreen);
    }

    [Fact]
    public void CharacterWalked_MovesItOnTheMapScreen()
    {
        Present(new CharacterWalkedEvent(_citizen, new Point(6, 5), new Point(7, 5)));

        Assert.Equal(new Point(7, 5), _root.MainScreen.MapScreen.GetInhabitantPosition(_citizen));
        Assert.Equal(new Point(6, 5), _root.World.CurrentMap.GetInhabitantPosition(_citizen));
    }

    [Fact]
    public void ItemContainerAddedAndRemoved_UpdateTheMapScreen()
    {
        ItemContainer container = new ItemContainer();

        Present(new ItemContainerAddedToMapEvent(_root.World.CurrentMap, new Point(3, 3), container));
        Assert.Throws<Exception>(() => _root.MainScreen.MapScreen.AddItemContainer(new Point(3, 3), new ItemContainer()));

        Present(new ItemContainerRemovedFromMapEvent(_root.World.CurrentMap, new Point(3, 3)));
        _root.MainScreen.MapScreen.AddItemContainer(new Point(3, 3), new ItemContainer());
    }

    [Fact]
    public void ConversationChoiceExecuted_OutsideADialog_ChangesNothing()
    {
        Blacksmith blacksmith = new Blacksmith(Guid.NewGuid(), "Rickard");
        Dialog dialog = new Dialog(blacksmith);

        Present(new ConversationChoiceExecutedEvent(_hero, dialog, dialog.CurrentPage.Choices[0]));

        Assert.IsType<ConsoleRoguelike.Application.Screens.Main.States.DefaultState>(_root.MainScreen.State);
        Assert.Same(_root.MainScreen, _root.ActiveScreen);
    }

    [Fact]
    public void Spark_OnANonCharacter_NamesItsKind()
    {
        Signpost signpost = new Signpost(Guid.NewGuid(), SignpostMessage.RickardsArmory);

        Assert.Contains("You cast Spark on Signpost dealing 2 dmg", Present(new SparkAbilityEvent(_hero, signpost, new AttackResult(2))));
    }

    [Fact]
    public void CharacterDied_OutOfSight_IsRemovedFromTheMapScreenWithoutLoggingIt()
    {
        string before = GameScreens.LogText(_root);

        Assert.Equal(before, Present(new CharacterDiedEvent(_farCitizen)));

        Assert.Throws<KeyNotFoundException>(() => _root.MainScreen.MapScreen.GetInhabitantPosition(_farCitizen));
    }

    [Fact]
    public void MeleeAttack_OnTheScreenButOutOfSight_IsNotShown()
    {
        string before = GameScreens.LogText(_root);
        _root.MainScreen.MapScreen.MoveInhabitant(_citizen, new Point(20, 5));

        Assert.False(_root.MainScreen.MapScreen.IsOutOfScreen(_root.MainScreen.MapScreen.WorldToScreenPosition(new Point(20, 5))));
        Assert.Equal(before, Present(new MeleeAttackEvent(_hero, _citizen, new AttackResult(4))));
    }

    [Fact]
    public void Announced_LogsTheLineOnlyForWhoHeardIt()
    {
        TownCrier crier = new TownCrier(Guid.NewGuid(), "Tobias");

        Assert.DoesNotContain("announces", Present(new CharacterAnnouncedEvent(crier, CrierAnnouncement.WipeYourBoots, new List<PlayerCharacter>())));
        Assert.Contains("Town Crier Tobias announces: 'Please wipe your boots",
                        Present(new CharacterAnnouncedEvent(crier, CrierAnnouncement.WipeYourBoots, new List<PlayerCharacter> { (PlayerCharacter)_hero })));
    }

    [Fact]
    public void StashMoves_LogTheItemTheCountOrTheGoldOfTheHero()
    {
        Assert.Matches("You deposited an +Apple", Present(new CharacterDepositedItemsEvent(_hero, Items(1))));
        Assert.Contains("You deposited 3 items", Present(new CharacterDepositedItemsEvent(_hero, Items(3))));
        Assert.Matches("You withdrew an +Apple", Present(new CharacterWithdrewItemsEvent(_hero, Items(1))));
        Assert.Contains("You withdrew 2 items", Present(new CharacterWithdrewItemsEvent(_hero, Items(2))));
        Assert.Contains("You deposited $70", Present(new CharacterDepositedGoldEvent(_hero, 70)));
        Assert.Contains("You withdrew $80", Present(new CharacterWithdrewGoldEvent(_hero, 80)));
    }

    [Fact]
    public void StashMovesAndRests_OfOthers_AreNotLogged()
    {
        Assert.DoesNotContain("deposited", Present(new CharacterDepositedItemsEvent(_citizen, Items(1))));
        Assert.DoesNotContain("deposited", Present(new CharacterDepositedGoldEvent(_citizen, 70)));
        Assert.DoesNotContain("withdrew", Present(new CharacterWithdrewItemsEvent(_citizen, Items(1))));
        Assert.DoesNotContain("withdrew", Present(new CharacterWithdrewGoldEvent(_citizen, 80)));
        Assert.DoesNotContain("rested", Present(new CharacterRestedEvent(_citizen, 24, 8, 2400)));
    }
}
