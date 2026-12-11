using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.Demo.Items.Materials;
using System.Reflection;

namespace ConsoleRoguelike.Demo.Tests.Content;

/// <summary>
/// Data-integrity checks over every content type of the Demo module: the reflection contracts that
/// <c>WorldGenerator</c>, <c>MapLoader</c> and the blueprints rely on. Adding content that breaks them fails here
/// instead of at game start.
/// </summary>
public class DemoContentTests
{
    // Excluded from testing (docs/Architecture.md §10).
    private static readonly Type[] ExcludedTypes = { typeof(Wolf) };

    private static IEnumerable<Type> ConcreteDemoTypes<T>()
    {
        return typeof(Hero).Assembly.GetTypes()
                                    .Where(x => typeof(T).IsAssignableFrom(x) && !x.IsAbstract && !x.IsInterface && !ExcludedTypes.Contains(x))
                                    .OrderBy(x => x.Name);
    }

    public static TheoryData<Type> DemoItemTypes()
    {
        TheoryData<Type> data = new TheoryData<Type>();
        foreach (Type type in ConcreteDemoTypes<Item>())
        {
            data.Add(type);
        }
        return data;
    }

    public static TheoryData<Type> DemoEquipmentTypes()
    {
        TheoryData<Type> data = new TheoryData<Type>();
        foreach (Type type in ConcreteDemoTypes<Equipment>())
        {
            data.Add(type);
        }
        return data;
    }

    private static Item CreateItem(Type itemType)
    {
        if (typeof(MadeOfMaterial).IsAssignableFrom(itemType))
            return (Item)Activator.CreateInstance(itemType, Guid.NewGuid(), new ItemCondition(50), new ItemQuality(50), Material.Iron);
        if (typeof(MadeOfFabric).IsAssignableFrom(itemType))
            return (Item)Activator.CreateInstance(itemType, Guid.NewGuid(), new ItemCondition(50), new ItemQuality(50), Fabric.Leather);
        return (Item)Activator.CreateInstance(itemType, Guid.NewGuid(), new ItemCondition(50), new ItemQuality(50));
    }

    [Theory]
    [MemberData(nameof(DemoItemTypes))]
    public void EveryItem_HasTheConstructorItsBlueprintUses(Type itemType)
    {
        Type[] expectedParameters = typeof(MadeOfMaterial).IsAssignableFrom(itemType) ? new[] { typeof(Guid), typeof(ItemCondition), typeof(ItemQuality), typeof(Material) }
                                  : typeof(MadeOfFabric).IsAssignableFrom(itemType) ? new[] { typeof(Guid), typeof(ItemCondition), typeof(ItemQuality), typeof(Fabric) }
                                  : new[] { typeof(Guid), typeof(ItemCondition), typeof(ItemQuality) };

        Assert.NotNull(itemType.GetConstructor(expectedParameters));
    }

    [Theory]
    [MemberData(nameof(DemoItemTypes))]
    public void EveryItem_KeepsTheIdConditionAndQualityItIsBuiltWith(Type itemType)
    {
        Guid id = Guid.NewGuid();
        ItemCondition condition = new ItemCondition(40);
        ItemQuality quality = new ItemQuality(60);
        object[] arguments = typeof(MadeOfMaterial).IsAssignableFrom(itemType) ? new object[] { id, condition, quality, Material.Steel }
                           : typeof(MadeOfFabric).IsAssignableFrom(itemType) ? new object[] { id, condition, quality, Fabric.Cloth }
                           : new object[] { id, condition, quality };

        Item item = (Item)Activator.CreateInstance(itemType, arguments);

        Assert.Equal(id, item.Id);
        Assert.Same(condition, item.Condition);
        Assert.Same(quality, item.Quality);
        Assert.True(item.Weight >= 0);
        Assert.True(item.Value >= 0, $"{itemType.Name} has a negative value ({item.Value})");
        Assert.True(Enum.IsDefined(item.Category));
    }

    [Theory]
    [MemberData(nameof(DemoEquipmentTypes))]
    public void EveryEquipment_IsWornOnAtLeastOneBodyPart(Type equipmentType)
    {
        Equipment equipment = (Equipment)CreateItem(equipmentType);

        Assert.NotEmpty(equipment.BodyParts);
        Assert.Equal(equipment.BodyParts.Length, equipment.BodyParts.Distinct().Count());
    }

    private static List<ItemEnchantment> CreateDemoEnchantments()
    {
        return new List<ItemEnchantment> { new ArcanistEnchantment(), new GildedEnchantment(), new WardingEnchantment(), new ArchmageEnchantment(), new ScoutingEnchantment() };
    }

    public static TheoryData<Type, Type> ApplicableEnchantments()
    {
        TheoryData<Type, Type> data = new TheoryData<Type, Type>();
        foreach (Type equipmentType in ConcreteDemoTypes<Equipment>())
        {
            foreach (ItemEnchantment enchantment in CreateDemoEnchantments().Where(x => x.CanBeAppliedTo(CreateItem(equipmentType))))
            {
                data.Add(equipmentType, enchantment.GetType());
            }
        }
        return data;
    }

    [Theory]
    [MemberData(nameof(DemoEquipmentTypes))]
    public void EveryEquipment_HasAnApplicableEnchantmentAtAnyRarity(Type equipmentType)
    {
        ItemEnchantments enchantments = new ItemEnchantments(CreateDemoEnchantments());
        Item item = CreateItem(equipmentType);

        foreach (ItemRarity rarity in Enum.GetValues<ItemRarity>().Where(x => x != ItemRarity.Common))
        {
            ItemEnchantment enchantment = enchantments.GetRandomApplicableEnchantment(item, rarity);

            Assert.True(enchantment.Rarity <= rarity);
            Assert.True(enchantment.CanBeAppliedTo(item));
        }
    }

    [Theory]
    [MemberData(nameof(ApplicableEnchantments))]
    public void EveryEquipment_AcceptsEveryEnchantmentThatClaimsToApplyToIt(Type equipmentType, Type enchantmentType)
    {
        Item item = CreateItem(equipmentType);
        ItemEnchantment enchantment = (ItemEnchantment)Activator.CreateInstance(enchantmentType);

        item.SetEnchantment(enchantment);

        Assert.Same(enchantment, item.Enchantment);
        Assert.Equal(enchantment.Rarity, item.Rarity);
    }

    [Theory]
    [InlineData(typeof(LongBow))]
    [InlineData(typeof(LightCrossbow))]
    public void ArcanistEnchantment_OnARangedWeapon_AddsItsMagicalOnHitEffect(Type rangedWeaponType)
    {
        Item weapon = CreateItem(rangedWeaponType);
        ArcanistEnchantment enchantment = new ArcanistEnchantment();

        weapon.SetEnchantment(enchantment);

        Assert.Same(enchantment, weapon.Enchantment);
        DealDamageOnHitEffect onHitEffect = Assert.IsType<DealDamageOnHitEffect>(Assert.Single(((RangedWeapon)weapon).OnHitEffects));
        Assert.Equal(DamageType.Magical, onHitEffect.DamageType);
        Assert.Equal(7, onHitEffect.Damage);
    }

    [Fact]
    public void ArcanistEnchantment_OnARangedWeapon_ItsAttacksCarryTheOnHitEffect()
    {
        LongBow bow = (LongBow)CreateItem(typeof(LongBow));
        bow.SetEnchantment(new ArcanistEnchantment());

        Attack attack = bow.GetRangedAttack(TestCharacters.CreateHero(), TestCharacters.CreateCitizen());

        Assert.IsType<DealDamageOnHitEffect>(Assert.Single(attack.OnHitEffects));
    }

    [Fact]
    public void BaseBerry_IsAbstractLikeTheOtherItemBases()
    {
        Assert.True(typeof(BaseBerry).IsAbstract);
    }

    [Fact]
    public void EveryAbilityAndEnchantment_HasTheParameterlessConstructorWorldGeneratorUses()
    {
        Assert.All(ConcreteDemoTypes<CharacterAbility>().Concat(ConcreteDemoTypes<ItemEnchantment>()), x => Assert.NotNull(x.GetConstructor(Type.EmptyTypes)));
    }

    [Fact]
    public void EveryAbility_BelongsToAMagicSkillWithAValidMinimum()
    {
        Assert.All(ConcreteDemoTypes<CharacterAbility>(), x =>
        {
            CharacterAbility ability = (CharacterAbility)Activator.CreateInstance(x);
            Assert.True(Enum.IsDefined(ability.ParentSkill));
            Assert.InRange(ability.MinimumSkillRequired, 0, 100);
        });
    }

    [Fact]
    public void EveryHumanoidBlueprint_HasAParameterlessConstructorAndAUniqueHumanoidType()
    {
        List<HumanoidBlueprint> blueprints = ConcreteDemoTypes<HumanoidBlueprint>().Select(x => (HumanoidBlueprint)Activator.CreateInstance(x)).ToList();

        Assert.NotEmpty(blueprints);
        Assert.Equal(blueprints.Count, blueprints.Select(x => x.HumanoidType).Distinct().Count());
        Assert.All(blueprints, x => Assert.NotNull(x.HumanoidType.GetConstructor(new[] { typeof(Guid), typeof(string) })));
    }

    [Fact]
    public void EveryHumanoidBlueprint_AlwaysCreatesAValidHumanoid()
    {
        World world = new TestWorldBuilder().WithAllDemoItemTypes().WithAllDemoEnchantments().Build();
        EventBag eventBag = new EventBag();

        foreach (HumanoidBlueprint blueprint in ConcreteDemoTypes<HumanoidBlueprint>().Select(x => (HumanoidBlueprint)Activator.CreateInstance(x)))
        {
            for (int i = 0; i < 200; i++)
            {
                Humanoid humanoid = blueprint.Create(Guid.NewGuid(), "Npc", world);

                Assert.IsType(blueprint.HumanoidType, humanoid);
                Assert.True(humanoid.Gold >= 0);
                Assert.All(humanoid.GetItems(), x => Assert.InRange(x.Condition.CurrentValue, 0, 100));
                Assert.All(Enum.GetValues<BodyPart>().Select(humanoid.GetEquipment).Where(x => x is not null), x => Assert.True(humanoid.HasItem(x)));
            }
        }
    }

    [Fact]
    public void EveryTradeStand_HasTheConstructorMapLoaderUses()
    {
        Assert.All(ConcreteDemoTypes<TradeStand>(), x => Assert.NotNull(x.GetConstructor(new[] { typeof(Guid), typeof(ItemContainer), typeof(int), typeof(Trader) })));
    }

    [Fact]
    public void EveryNpc_CanBeCreatedWithTheIdAndNameTheLevelGivesIt()
    {
        Assert.All(ConcreteDemoTypes<Character>().Where(x => x.GetConstructor(new[] { typeof(Guid), typeof(string) }) is not null), x =>
        {
            Character character = (Character)Activator.CreateInstance(x, Guid.NewGuid(), "Npc");
            Assert.Equal("Npc", character.Name);
            Assert.True(character.GetResourceMaxValue(CharacterResource.Hp) > 0);
        });
    }
}
