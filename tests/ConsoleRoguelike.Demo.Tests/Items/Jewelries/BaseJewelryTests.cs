namespace ConsoleRoguelike.Demo.Tests.Items.Jewelries;

public class BaseJewelryTests
{
    private static Ring CreateRing(Material material = Material.Iron, int condition = 0, int quality = 0)
    {
        return new Ring(Guid.NewGuid(), new ItemCondition(condition), new ItemQuality(quality), material);
    }

    [Fact]
    public void Ring_HasRingCategoryAndFingerSlots()
    {
        Ring ring = CreateRing(Material.Steel);

        Assert.Equal(ItemCategory.Ring, ring.Category);
        Assert.Equal(new[] { BodyPart.LeftFinger, BodyPart.RightFinger }, ring.BodyParts);
        Assert.Equal(Material.Steel, ring.Material);
    }

    [Fact]
    public void Necklace_HasNecklaceCategoryAndNeckSlot()
    {
        Necklace necklace = new Necklace(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), Material.Iron);

        Assert.Equal(ItemCategory.Necklace, necklace.Category);
        Assert.Equal(new[] { BodyPart.Neck }, necklace.BodyParts);
    }

    [Theory]
    [InlineData(Material.Bronze, 150)]
    [InlineData(Material.Iron, 200)]
    [InlineData(Material.Steel, 300)]
    public void BaseValue_ScalesWithTheMaterial(Material material, int expected)
    {
        Assert.Equal(expected, CreateRing(material).BaseValue);
    }

    [Theory]
    [InlineData(Material.Bronze, 0, 0, 11)]
    [InlineData(Material.Iron, 0, 0, 15)]
    [InlineData(Material.Steel, 0, 0, 22)]
    [InlineData(Material.Iron, 100, 100, 30)]
    public void GetResistance_ResistsExactlyOneMagicResistanceScaledByMaterialConditionAndQuality(Material material, int condition, int quality, int expected)
    {
        Ring ring = CreateRing(material, condition, quality);

        int magical = ring.GetResistance(Resistance.Magical);
        int phantasmal = ring.GetResistance(Resistance.Phantasmal);

        Assert.Equal(expected, magical + phantasmal);
        Assert.True(magical == 0 || phantasmal == 0);
        Assert.Equal(0, ring.GetResistance(Resistance.Physical));
    }

    [Fact]
    public void Constructor_RandomlyChoosesBetweenMagicalAndPhantasmalResistance()
    {
        HashSet<Resistance> chosenResistances = new HashSet<Resistance>();

        for (int i = 0; i < 500 && chosenResistances.Count < 2; i++)
        {
            Ring ring = CreateRing();
            chosenResistances.Add(ring.GetResistance(Resistance.Magical) > 0 ? Resistance.Magical : Resistance.Phantasmal);
        }

        Assert.Equal(new[] { Resistance.Magical, Resistance.Phantasmal }, chosenResistances.OrderBy(x => x));
    }

    [Theory]
    [InlineData(Resistance.Magical, Resistance.Phantasmal)]
    [InlineData(Resistance.Phantasmal, Resistance.Magical)]
    public void SetResistance_ReplacesTheRandomOne(Resistance resistance, Resistance other)
    {
        Ring ring = CreateRing();

        ring.SetResistance(resistance);

        Assert.Equal(15, ring.GetResistance(resistance));
        Assert.Equal(0, ring.GetResistance(other));
    }
}
