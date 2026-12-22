namespace ConsoleRoguelike.Demo.Tests.Items;

public class ItemPoolTests
{
    private static readonly Dictionary<Material, int> AnyMaterial = Enum.GetValues<Material>().ToDictionary(x => x, _ => 1);
    private static readonly Dictionary<Fabric, int> AnyFabric = Enum.GetValues<Fabric>().ToDictionary(x => x, _ => 1);

    public static TheoryData<ItemPool, Type> PoolsAndNewItems => new TheoryData<ItemPool, Type>
    {
        { ItemPool.Weapons, typeof(TestPoolWeapon) },
        { ItemPool.Armors, typeof(TestPoolArmor) },
        { ItemPool.Potions, typeof(TestPoolPotion) },
        { ItemPool.Berries, typeof(TestPoolBerry) },
        { ItemPool.Wands, typeof(TestPoolWand) },
        { ItemPool.Scrolls, typeof(TestPoolScroll) },
        { ItemPool.FoodIngredients, typeof(TestPoolIngredient) },
        { ItemPool.BasicFood, typeof(TestPoolBasicFood) },
        { ItemPool.Dishes, typeof(TestPoolDish) },
        { ItemPool.Drinks, typeof(TestPoolDrink) },
        { ItemPool.Jewelry, typeof(TestPoolJewel) },
    };

    [Theory]
    [MemberData(nameof(PoolsAndNewItems))]
    public void EveryPool_DrawsANewItemOfItsKind(ItemPool pool, Type newItem)
    {
        World world = new TestWorldBuilder().WithItemTypes(DemoItems.ConcreteTypes().Append(newItem).ToArray()).Build();
        PoolItemBlueprint blueprint = new PoolItemBlueprint(pool, 50, 50, 50, 50, null, AnyMaterial, AnyFabric);

        //It's 1 in 39 in the largest pool, so this many draws don't miss it.
        Assert.Contains(Enumerable.Range(0, 2000).Select(_ => blueprint.Build(world).GetType()), x => x == newItem);
    }

    [Fact]
    public void Pools_OnlyHaveTheirKind()
    {
        List<Type> types = DemoItems.ConcreteTypes().ToList();

        Assert.All(ItemPool.Weapons.GetTypes(types), x => Assert.True(x.IsAssignableTo(typeof(MeleeWeapon)) || x.IsAssignableTo(typeof(RangedWeapon))));
        Assert.All(ItemPool.Armors.GetTypes(types), x => Assert.True(x.IsAssignableTo(typeof(BaseLightArmor)) || x.IsAssignableTo(typeof(BaseHeavyArmor)) || x.IsAssignableTo(typeof(BaseShield))));
        Assert.DoesNotContain(typeof(InertWand), ItemPool.Wands.GetTypes(types));
        Assert.DoesNotContain(typeof(RottenMatter), ItemPool.FoodIngredients.GetTypes(types));
        Assert.DoesNotContain(typeof(Beer), ItemPool.BasicFood.GetTypes(types));
        Assert.Contains(typeof(PurpleBerry), ItemPool.Berries.GetTypes(types));
        Assert.Contains(typeof(PurpleBerry), ItemPool.FoodIngredients.GetTypes(types));
    }

    [Fact]
    public void Contains_AbstractType_IsFalse()
    {
        Assert.False(ItemPool.Dishes.Contains(typeof(BaseDish)));
    }
}
