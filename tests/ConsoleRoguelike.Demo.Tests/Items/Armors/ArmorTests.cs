namespace ConsoleRoguelike.Demo.Tests.Items.Armors;

/// <summary>
/// Covers <see cref="BaseHeavyArmor"/> and <see cref="BaseLightArmor"/> through their concrete armors.
/// </summary>
public class ArmorTests
{
    private static Platemail CreatePlatemail(Material material, int condition = 0, int quality = 0)
    {
        return new Platemail(Guid.NewGuid(), new ItemCondition(condition), new ItemQuality(quality), material);
    }

    private static Vest CreateVest(Fabric fabric, int condition = 0, int quality = 0)
    {
        return new Vest(Guid.NewGuid(), new ItemCondition(condition), new ItemQuality(quality), fabric);
    }

    [Fact]
    public void HeavyArmor_HasHeavyArmorCategoryAndMaterial()
    {
        Platemail platemail = CreatePlatemail(Material.Steel);

        Assert.Equal(ItemCategory.ArmorHeavy, platemail.Category);
        Assert.Equal(Material.Steel, platemail.Material);
    }

    [Theory]
    [InlineData(Material.Bronze, 188)]
    [InlineData(Material.Iron, 250)]
    [InlineData(Material.Steel, 375)]
    public void HeavyArmor_BaseValueScalesWithTheMaterial(Material material, int expected)
    {
        Assert.Equal(expected, CreatePlatemail(material).BaseValue);
    }

    [Theory]
    [InlineData(Material.Bronze, 0, 0, 22)]
    [InlineData(Material.Iron, 0, 0, 30)]
    [InlineData(Material.Steel, 0, 0, 45)]
    [InlineData(Material.Iron, 100, 100, 60)]
    public void HeavyArmor_PhysicalResistanceScalesWithMaterialConditionAndQuality(Material material, int condition, int quality, int expected)
    {
        Assert.Equal(expected, CreatePlatemail(material, condition, quality).GetResistance(Resistance.Physical));
    }

    [Theory]
    [InlineData(Resistance.Magical)]
    [InlineData(Resistance.Phantasmal)]
    public void HeavyArmor_OnlyResistsPhysicalDamage(Resistance resistance)
    {
        Assert.Equal(0, CreatePlatemail(Material.Steel).GetResistance(resistance));
    }

    [Fact]
    public void LightArmor_HasLightArmorCategoryAndFabric()
    {
        Vest vest = CreateVest(Fabric.Hardleather);

        Assert.Equal(ItemCategory.ArmorLight, vest.Category);
        Assert.Equal(Fabric.Hardleather, vest.Fabric);
    }

    [Theory]
    [InlineData(Fabric.Cloth, 50)]
    [InlineData(Fabric.Leather, 100)]
    [InlineData(Fabric.Hardleather, 150)]
    public void LightArmor_BaseValueScalesWithTheFabric(Fabric fabric, int expected)
    {
        Assert.Equal(expected, CreateVest(fabric).BaseValue);
    }

    [Theory]
    [InlineData(Fabric.Cloth, 0, 0, 6)]
    [InlineData(Fabric.Leather, 0, 0, 12)]
    [InlineData(Fabric.Hardleather, 0, 0, 18)]
    [InlineData(Fabric.Leather, 100, 100, 24)]
    public void LightArmor_PhysicalResistanceScalesWithFabricConditionAndQuality(Fabric fabric, int condition, int quality, int expected)
    {
        Assert.Equal(expected, CreateVest(fabric, condition, quality).GetResistance(Resistance.Physical));
    }

    [Theory]
    [InlineData(Resistance.Magical)]
    [InlineData(Resistance.Phantasmal)]
    public void LightArmor_OnlyResistsPhysicalDamage(Resistance resistance)
    {
        Assert.Equal(0, CreateVest(Fabric.Hardleather).GetResistance(resistance));
    }

    public static TheoryData<Equipment, BodyPart> ArmorSlots => new TheoryData<Equipment, BodyPart>
    {
        { new Gauntlets(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron), BodyPart.Hands },
        { new Greaves(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron), BodyPart.Feet },
        { new Helmet(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron), BodyPart.Head },
        { new Platemail(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron), BodyPart.Chest },
        { new Boots(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Fabric.Leather), BodyPart.Feet },
        { new Gloves(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Fabric.Leather), BodyPart.Hands },
        { new Vest(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Fabric.Leather), BodyPart.Chest },
    };

    [Theory]
    [MemberData(nameof(ArmorSlots))]
    public void Armor_IsWornOnItsBodyPart(Equipment armor, BodyPart expected)
    {
        Assert.Equal(new[] { expected }, armor.BodyParts);
    }

    [Fact]
    public void Legguards_AreWornOnTheLegs()
    {
        Legguards legguards = new Legguards(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron);

        Assert.Equal(new[] { BodyPart.Legs }, legguards.BodyParts);
    }

    [Fact]
    public void Pants_AreWornOnTheLegs()
    {
        Pants pants = new Pants(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Fabric.Leather);

        Assert.Equal(new[] { BodyPart.Legs }, pants.BodyParts);
    }

    [Fact]
    public void Coif_IsWornOnTheHead()
    {
        Coif coif = new Coif(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Fabric.Leather);

        Assert.Equal(new[] { BodyPart.Head }, coif.BodyParts);
    }

    [Fact]
    public void HeavyArmorSet_EveryPieceCanBeWornAtTheSameTime()
    {
        Hero hero = TestCharacters.CreateHero();
        EventBag eventBag = new EventBag();
        List<Equipment> armorSet = new List<Equipment>
        {
            new Helmet(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron),
            new Platemail(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron),
            new Gauntlets(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron),
            new Legguards(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron),
            new Greaves(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron),
        };

        foreach (Equipment armor in armorSet)
        {
            hero.EquipItem((Item)armor, armor.BodyParts[0], eventBag);
        }

        Assert.All(armorSet, x => Assert.Same(x, hero.GetEquipment(x.BodyParts[0])));
        Assert.Empty(eventBag.Events.OfType<CharacterUnequippedItemEvent>());
    }

    [Fact]
    public void LightArmorSet_EveryPieceCanBeWornAtTheSameTime()
    {
        Hero hero = TestCharacters.CreateHero();
        EventBag eventBag = new EventBag();
        List<Equipment> armorSet = new List<Equipment>
        {
            new Coif(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Fabric.Leather),
            new Vest(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Fabric.Leather),
            new Gloves(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Fabric.Leather),
            new Pants(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Fabric.Leather),
            new Boots(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Fabric.Leather),
        };

        foreach (Equipment armor in armorSet)
        {
            hero.EquipItem((Item)armor, armor.BodyParts[0], eventBag);
        }

        Assert.All(armorSet, x => Assert.Same(x, hero.GetEquipment(x.BodyParts[0])));
        Assert.Empty(eventBag.Events.OfType<CharacterUnequippedItemEvent>());
    }

    [Fact]
    public void EquippedArmors_AddTheirResistancesToTheWearer()
    {
        Hero wearer = TestCharacters.CreateHero();

        wearer.EquipItem(CreatePlatemail(Material.Steel), BodyPart.Chest, new EventBag());
        wearer.EquipItem(new Gauntlets(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Steel), BodyPart.Hands, new EventBag());

        Assert.Equal(45 + 12, wearer.GetResistance(Resistance.Physical));
    }

    [Fact]
    public void EquippingAnArmorOnAnOccupiedSlot_ReplacesTheResistance()
    {
        Hero wearer = TestCharacters.CreateHero();

        wearer.EquipItem(CreatePlatemail(Material.Steel), BodyPart.Chest, new EventBag());
        wearer.EquipItem(CreateVest(Fabric.Leather), BodyPart.Chest, new EventBag());

        Assert.Equal(12, wearer.GetResistance(Resistance.Physical));
    }

    [Fact]
    public void EquippedArmor_ReducesPhysicalDamage()
    {
        Hero wearer = TestCharacters.CreateHero();
        World world = new TestWorldBuilder().WithInhabitant(wearer, new Point(1, 1)).Build();
        wearer.EquipItem(CreatePlatemail(Material.Iron, 100, 100), BodyPart.Chest, new EventBag());

        AttackResult result = wearer.ReceiveAttack(new Attack(TestCharacters.CreateCitizen(), AttackType.Melee, DamageType.Physical, 36, 100, 0, null), world, new EventBag());

        Assert.Equal(22, result.DamageDealt);
        Assert.Equal(78, wearer.GetResourceCurrentValue(CharacterResource.Hp));
    }
}
