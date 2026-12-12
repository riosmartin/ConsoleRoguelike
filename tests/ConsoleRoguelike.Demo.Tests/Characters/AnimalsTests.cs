namespace ConsoleRoguelike.Demo.Tests.Characters;

/// <summary>
/// What <see cref="BaseAnimal"/> gives to every animal: stats, attacks and the meat they drop.
/// </summary>
public class AnimalsTests
{
    public static TheoryData<Type, int, int, int, int> Stats => new TheoryData<Type, int, int, int, int>
    {
        { typeof(Wolf), 40, 100, 10, 75 },
        { typeof(GiantRat), 20, 60, 5, 50 },
    };

    private static Creature Create(Type animalType)
    {
        return (Creature)new CreatureBlueprint(animalType).Create(Guid.NewGuid(), null);
    }

    [Theory]
    [MemberData(nameof(Stats))]
    public void AttackingAnimals_HaveTheirStatsAndAPhysicalMeleeAttack(Type animalType, int hp, int sp, int damage, int attackCost)
    {
        Creature animal = Create(animalType);

        Assert.Equal(hp, animal.GetResourceMaxValue(CharacterResource.Hp));
        Assert.Equal(sp, animal.GetResourceMaxValue(CharacterResource.Sp));
        Assert.Equal(50, animal.GetWalkCost());
        Assert.Equal(attackCost, animal.GetMeleeAttacksCost());
        Attack attack = Assert.Single(animal.GetMeleeAttacks(TestCharacters.CreateHero()));
        Assert.Equal(damage, attack.Damage);
        Assert.Equal(DamageType.Physical, attack.DamageType);
        Assert.Same(animal, attack.Attacker);
    }

    [Fact]
    public void Bunny_WalksForHalfTheCostAndHasNoAttacks()
    {
        Creature bunny = Create(typeof(Bunny));

        Assert.Equal(10, bunny.GetResourceMaxValue(CharacterResource.Hp));
        Assert.Equal(75, bunny.GetResourceMaxValue(CharacterResource.Sp));
        Assert.Equal(25, bunny.GetWalkCost());
        Assert.Equal(0, bunny.GetMeleeAttacksCost());
        Assert.Empty(bunny.GetMeleeAttacks(TestCharacters.CreateHero()));
    }

    [Theory]
    [InlineData(typeof(Wolf))]
    [InlineData(typeof(GiantRat))]
    [InlineData(typeof(Bunny))]
    public void EveryAnimal_HasNoNameConversationNorRangedAttacks(Type animalType)
    {
        Creature animal = Create(animalType);

        Assert.Empty(animal.Name);
        Assert.Null(animal.Conversation);
        Assert.Empty(animal.GetRangedAttacks(TestCharacters.CreateHero()));
        Assert.Equal(0, animal.GetRangedAttacksCost());
    }

    [Theory]
    [InlineData(typeof(Wolf), 3, 5)]
    [InlineData(typeof(GiantRat), 0, 1)]
    [InlineData(typeof(Bunny), 1, 1)]
    public void Die_DropsRawMeatAndOnlyReportsItWhenThereIsAny(Type animalType, int minMeat, int maxMeat)
    {
        HashSet<int> meatCounts = new HashSet<int>();

        for (int i = 0; i < 200; i++)
        {
            Creature animal = Create(animalType);
            World world = new TestWorldBuilder().WithSize(3, 3).WithInhabitant(animal, new Point(1, 1)).Build();
            EventBag eventBag = new EventBag();

            animal.Die(world, eventBag);

            List<Item> items = world.CurrentMap.GetItemContainerAt(new Point(1, 1))?.GetItems() ?? new List<Item>();
            Assert.All(items, x => Assert.InRange(Assert.IsType<RawMeat>(x).Quality.CurrentValue, 50, 100));
            Assert.Equal(items.Any() ? 1 : 0, eventBag.Events.OfType<CharacterDroppedItemsEvent>().Count());
            Assert.False(world.CurrentMap.InhabitantExists(animal));
            meatCounts.Add(items.Count);
        }

        Assert.Equal(Enumerable.Range(minMeat, maxMeat - minMeat + 1), meatCounts.OrderBy(x => x));
    }
}
