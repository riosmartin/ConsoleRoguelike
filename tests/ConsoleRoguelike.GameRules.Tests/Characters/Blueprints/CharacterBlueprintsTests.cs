namespace ConsoleRoguelike.GameRules.Tests.Characters.Blueprints;

/// <summary>
/// <see cref="HumanoidBlueprint"/> and <see cref="CreatureBlueprint"/>.
/// </summary>
public class CharacterBlueprintsTests
{
    private readonly World _world = new TestWorldBuilder().Build();

    private static BlueprintExecutor Always(Func<Item> factory)
    {
        return new BlueprintExecutor(new FixedItemBlueprint(factory), 100);
    }

    [Fact]
    public void HumanoidBlueprint_NullArguments_Throw()
    {
        Assert.Throws<ArgumentNullException>(() => new TestHumanoidBlueprint(null, new List<BlueprintExecutor>()));
        Assert.Throws<ArgumentNullException>(() => new TestHumanoidBlueprint(typeof(BlueprintHumanoid), null));
    }

    [Fact]
    public void HumanoidBlueprint_Create_BuildsTheHumanoidWithIdAndName()
    {
        Guid id = Guid.NewGuid();
        TestHumanoidBlueprint blueprint = new TestHumanoidBlueprint(typeof(BlueprintHumanoid), new List<BlueprintExecutor>());

        Humanoid humanoid = blueprint.Create(id, "Rick", _world);

        Assert.IsType<BlueprintHumanoid>(humanoid);
        Assert.Equal(id, humanoid.Id);
        Assert.Equal("Rick", humanoid.Name);
        Assert.Equal(typeof(BlueprintHumanoid), blueprint.HumanoidType);
    }

    [Fact]
    public void HumanoidBlueprint_Create_GivesTheStartingItems()
    {
        Item first = TestItems.Create();
        Item second = TestItems.Create();
        TestHumanoidBlueprint blueprint = new TestHumanoidBlueprint(typeof(BlueprintHumanoid), new List<BlueprintExecutor> { Always(() => first), Always(() => second) });

        Humanoid humanoid = blueprint.Create(Guid.NewGuid(), "Rick", _world);

        Assert.Equal(new[] { first, second }, humanoid.GetItems());
    }

    [Fact]
    public void HumanoidBlueprint_Create_StartingGoldIsAddedAsGold()
    {
        TestHumanoidBlueprint blueprint = new TestHumanoidBlueprint(typeof(BlueprintHumanoid), new List<BlueprintExecutor> { new BlueprintExecutor(new GoldPouchBlueprint(30, 30), 100) });

        Humanoid humanoid = blueprint.Create(Guid.NewGuid(), "Rick", _world);

        Assert.Equal(30, humanoid.Gold);
        Assert.Empty(humanoid.GetItems());
    }

    [Fact]
    public void HumanoidBlueprint_Create_EquipsEquipmentInTheFirstFreeSlot()
    {
        TestEquipment firstRing = new TestEquipment(BodyPart.LeftFinger, BodyPart.RightFinger);
        TestEquipment secondRing = new TestEquipment(BodyPart.LeftFinger, BodyPart.RightFinger);
        TestEquipment thirdRing = new TestEquipment(BodyPart.LeftFinger, BodyPart.RightFinger);
        firstRing.AddCharacterMutator(new StatMutator(CharacterStat.Dodge, 1));
        TestHumanoidBlueprint blueprint = new TestHumanoidBlueprint(typeof(BlueprintHumanoid), new List<BlueprintExecutor>
        {
            Always(() => firstRing),
            Always(() => secondRing),
            Always(() => thirdRing),
        });

        Humanoid humanoid = blueprint.Create(Guid.NewGuid(), "Rick", _world);

        Assert.Same(firstRing, humanoid.GetEquipment(BodyPart.LeftFinger));
        Assert.Same(secondRing, humanoid.GetEquipment(BodyPart.RightFinger));
        Assert.Null(humanoid.LocateEquipment(thirdRing));
        Assert.Equal(new Item[] { firstRing, secondRing, thirdRing }, humanoid.GetItems());
        Assert.Equal(1, humanoid.GetStat(CharacterStat.Dodge));
    }

    [Fact]
    public void CreatureBlueprint_NullType_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new CreatureBlueprint(null));
    }

    [Fact]
    public void CreatureBlueprint_Create_BuildsTheCreatureWithTheId()
    {
        Guid id = Guid.NewGuid();

        Character creature = new CreatureBlueprint(typeof(BlueprintCreature)).Create(id, _world);

        Assert.Equal(id, Assert.IsType<BlueprintCreature>(creature).CreatedWithId);
    }

    [Fact]
    public void HumanoidBlueprint_Create_ATwoHandedKeepsBothHands()
    {
        TestTwoHandedEquipment twoHanded = new TestTwoHandedEquipment();
        TestEquipment oneHanded = new TestEquipment(BodyPart.MainHand, BodyPart.OffHand);
        TestHumanoidBlueprint blueprint = new TestHumanoidBlueprint(typeof(BlueprintHumanoid), new List<BlueprintExecutor> { Always(() => twoHanded), Always(() => oneHanded) });

        Humanoid humanoid = blueprint.Create(Guid.NewGuid(), "Rick", _world);

        Assert.Same(twoHanded, humanoid.GetEquipment(BodyPart.MainHand));
        Assert.Null(humanoid.GetEquipment(BodyPart.OffHand));
    }

    [Theory]
    [InlineData(BodyPart.MainHand)]
    [InlineData(BodyPart.OffHand)]
    public void HumanoidBlueprint_Create_ATwoHandedNeedsBothHandsFree(BodyPart occupiedHand)
    {
        TestEquipment held = new TestEquipment(occupiedHand);
        TestTwoHandedEquipment twoHanded = new TestTwoHandedEquipment();
        TestHumanoidBlueprint blueprint = new TestHumanoidBlueprint(typeof(BlueprintHumanoid), new List<BlueprintExecutor> { Always(() => held), Always(() => twoHanded) });

        Humanoid humanoid = blueprint.Create(Guid.NewGuid(), "Rick", _world);

        Assert.Same(held, humanoid.GetEquipment(occupiedHand));
        Assert.Null(humanoid.LocateEquipment(twoHanded));
        Assert.True(humanoid.HasItem(twoHanded));
    }

    [Fact]
    public void HumanoidBlueprint_Create_CarriesTheStockWithoutEquippingIt()
    {
        TestEquipment worn = new TestEquipment(BodyPart.Head);
        TestEquipment stockRing = new TestEquipment(BodyPart.LeftFinger, BodyPart.RightFinger);
        Item stockItem = TestItems.Create();
        TestHumanoidBlueprint blueprint = new TestHumanoidBlueprint(typeof(BlueprintHumanoid),
                                                                    new List<BlueprintExecutor> { Always(() => worn) },
                                                                    new List<BlueprintExecutor> { Always(() => stockRing), Always(() => stockItem) });

        Humanoid humanoid = blueprint.Create(Guid.NewGuid(), "Rick", _world);

        Assert.Equal(new Item[] { worn, stockRing, stockItem }, humanoid.GetItems());
        Assert.Same(worn, humanoid.GetEquipment(BodyPart.Head));
        Assert.Null(humanoid.LocateEquipment(stockRing));
    }

    [Fact]
    public void HumanoidBlueprint_NullStock_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new TestHumanoidBlueprint(typeof(BlueprintHumanoid), new List<BlueprintExecutor>(), null));
    }
}
