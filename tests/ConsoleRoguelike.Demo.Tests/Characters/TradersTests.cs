using ConsoleRoguelike.Demo.Items.Instances.Ingots;
using ConsoleRoguelike.Demo.Items.Instances.Recipes;
using ConsoleRoguelike.Demo.Items.Instances.Ammunition;

namespace ConsoleRoguelike.Demo.Tests.Characters;

/// <summary>
/// What every trader has in common (<see cref="BaseTrader"/>), and what each one buys.
/// </summary>
public class TradersTests
{
    private readonly EventBag _eventBag = new EventBag();

    public static TheoryData<Type> TraderTypes => new TheoryData<Type>
    {
        typeof(Blacksmith), typeof(Alchemist), typeof(MagicMerchant), typeof(FoodVendor), typeof(Jeweller), typeof(Innkeeper), typeof(Banker),
    };

    private static BaseTrader Create(Type traderType)
    {
        return (BaseTrader)Activator.CreateInstance(traderType, Guid.NewGuid(), "Trader");
    }

    [Theory]
    [MemberData(nameof(TraderTypes))]
    public void Trader_IsAToughCitizenThatCanCarryAllItsStock(Type traderType)
    {
        BaseTrader trader = Create(traderType);

        Assert.Equal(300, trader.GetResourceMaxValue(CharacterResource.Hp));
        Assert.Equal(300, trader.GetResourceCurrentValue(CharacterResource.Hp));
        Assert.Equal(10000, trader.GetStat(CharacterStat.CarryingCapacity));
        Assert.True(trader.HasFaction(CharacterFaction.Citizen));
    }

    [Theory]
    [MemberData(nameof(TraderTypes))]
    public void Trader_RestoredFromItsState_DoesNotGainCapacityAgain(Type traderType)
    {
        BaseTrader restored = (BaseTrader)CapturedStates.AssertRoundTrip((Entity)Create(traderType));

        Assert.Equal(10000, restored.GetStat(CharacterStat.CarryingCapacity));
        Assert.Equal(300, restored.GetResourceMaxValue(CharacterResource.Hp));
    }

    [Theory]
    [MemberData(nameof(TraderTypes))]
    public void Trader_NeverLeavesItsPlaceAndHitsBack(Type traderType)
    {
        BaseTrader trader = Create(traderType);
        Hero hero = TestCharacters.CreateHero();
        World world = new TestWorldBuilder().WithInhabitant(trader, new Point(5, 5)).WithInhabitant(hero, new Point(8, 5)).Build();
        trader.ReceiveAttack(new Attack(hero, AttackType.Ranged, DamageType.True, 1, 100, 0, null), world, _eventBag);

        Assert.IsType<PassAction>(trader.GetAction(world));

        world.CurrentMap.MoveInhabitant(hero, new Point(6, 5));
        trader.ReceiveAttack(new Attack(hero, AttackType.Melee, DamageType.True, 1, 100, 0, null), world, _eventBag);

        Assert.Equal(new Point(6, 5), Assert.IsType<MeleeAttackAction>(trader.GetAction(world)).Target);
    }

    [Theory]
    [MemberData(nameof(TraderTypes))]
    public void Conversation_OffersItsServicesStoryAndBye(Type traderType)
    {
        ConversationPage home = Create(traderType).Conversation.HomePage;
        Type[] services = traderType == typeof(Innkeeper) ? new[] { typeof(TradeConversationChoice), typeof(RestConversationChoice) }
                          : traderType == typeof(Banker) ? new[] { typeof(StashConversationChoice) }
                          : new[] { typeof(TradeConversationChoice) };

        Assert.Equal(services.Length + 2, home.Choices.Count);
        Assert.Equal(services, home.Choices.Take(services.Length).Select(x => x.GetType()));
        ChangePageConversationChoice story = Assert.IsAssignableFrom<ChangePageConversationChoice>(home.Choices[services.Length]);
        Assert.Equal($"{traderType.Name}StoryChoice", story.GetType().Name);
        Assert.Equal($"{traderType.Name}ConversationStoryPage", story.NextPage.GetType().Name);
        Assert.IsType<GoToHomeConversationChoice>(Assert.Single(story.NextPage.Choices));
        Assert.IsType<ByeConversationChoice>(home.Choices.Last());
    }

    [Theory]
    [MemberData(nameof(TraderTypes))]
    public void WhatItWears_IsNeitherForSaleNorToBeStolen(Type traderType)
    {
        BaseTrader trader = Create(traderType);
        Item worn = DemoItems.Create(typeof(Ring));
        Item spare = DemoItems.Create(typeof(Ring));
        Item apple = DemoItems.Create(typeof(Apple));
        trader.AddItem(worn);
        trader.AddItem(spare);
        trader.AddItem(apple);
        trader.EquipItem(worn, BodyPart.LeftFinger, _eventBag);

        Assert.Equal(new[] { spare, apple }, trader.GetItemsForSale());
        Assert.Equal(new[] { spare, apple }, trader.GetStealableItems());
        Assert.Contains(worn, trader.GetItems());
    }

    [Theory]
    [MemberData(nameof(TraderTypes))]
    public void RefusesService_WhileTheCitizensAreHostileToTheCustomer(Type traderType)
    {
        BaseTrader trader = Create(traderType);
        Hero hero = TestCharacters.CreateHero();
        World world = new TestWorldBuilder().WithInhabitant(trader, new Point(5, 5)).WithInhabitant(hero, new Point(8, 5)).Build();
        Assert.False(trader.RefusesService(hero, world));

        world.SetFactionHostility(CharacterFaction.Citizen, CharacterFaction.Player, _eventBag);

        Assert.True(trader.RefusesService(hero, world));
        Assert.False(trader.IsHostileTo(hero, world));
        trader.OnPlayerLeftMap();
        Assert.True(trader.RefusesService(hero, world));
    }

    public static TheoryData<Type, Type[]> WhatEachBuys => new TheoryData<Type, Type[]>
    {
        { typeof(Blacksmith), new[] { typeof(LongSword), typeof(LongBow), typeof(Vest), typeof(Helmet), typeof(WoodLog), typeof(Torch), typeof(CampfireKit), typeof(IronIngot), typeof(LongSwordRecipeItem), typeof(Arrow), typeof(Bolt) } },
        { typeof(Alchemist), new[] { typeof(RedPotion), typeof(RedBerry), typeof(PurpleBerry), typeof(EmptyFlask), typeof(WaterFlask), typeof(BluePotionRecipeItem) } },
        { typeof(MagicMerchant), new[] { typeof(SparkWand), typeof(InertWand), typeof(BlankScroll), typeof(SparkWandRecipeItem) } },
        { typeof(FoodVendor), new[] { typeof(Apple), typeof(RawMeat), typeof(Carrot), typeof(RedBerry), typeof(PurpleBerry), typeof(Hop), typeof(Yeast) } },
        { typeof(Jeweller), new[] { typeof(Ring), typeof(Necklace) } },
        { typeof(Innkeeper), new[] { typeof(Bread), typeof(MeatStew), typeof(Beer), typeof(MeatStewRecipeItem) } },
        { typeof(Banker), Array.Empty<Type>() },
    };

    [Theory]
    [MemberData(nameof(WhatEachBuys))]
    public void Buys_OnlyWhatItTrades(Type traderType, Type[] bought)
    {
        Type[] samples =
        {
            typeof(LongSword), typeof(LongBow), typeof(Vest), typeof(Helmet), typeof(Ring), typeof(Necklace), typeof(RedPotion), typeof(EmptyFlask),
            typeof(RedBerry), typeof(PurpleBerry), typeof(SparkWand), typeof(InertWand), typeof(BlankScroll), typeof(Apple), typeof(RawMeat),
            typeof(Carrot), typeof(Bread), typeof(MeatStew), typeof(Beer), typeof(RottenMatter),
            typeof(WoodLog), typeof(Torch), typeof(CampfireKit), typeof(IronIngot), typeof(WaterFlask), typeof(Hop), typeof(Yeast),
            typeof(LongSwordRecipeItem), typeof(BluePotionRecipeItem), typeof(SparkWandRecipeItem), typeof(MeatStewRecipeItem),
            typeof(Arrow), typeof(Bolt),
        };
        BaseTrader trader = Create(traderType);

        IEnumerable<string> actual = samples.Where(x => trader.Buys(DemoItems.Create(x))).Select(x => x.Name);

        Assert.Equal(bought.Select(x => x.Name).OrderBy(x => x), actual.OrderBy(x => x));
    }

    [Fact]
    public void Buys_NobodyBuysRottenMatter()
    {
        Item rotten = DemoItems.Create(typeof(RottenMatter));
        List<Type> types = typeof(BaseTrader).Assembly.GetTypes().Where(x => x.IsSubclassOf(typeof(BaseTrader)) && !x.IsAbstract).ToList();

        Assert.Equal(8, types.Count);
        Assert.All(types, x => Assert.False(Create(x).Buys(rotten)));
    }
}
