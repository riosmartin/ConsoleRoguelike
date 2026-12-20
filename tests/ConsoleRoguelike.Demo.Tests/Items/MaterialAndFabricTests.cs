using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.Demo.Items.Materials;

namespace ConsoleRoguelike.Demo.Tests.Items;

public class MaterialAndFabricTests
{
    [Theory]
    [InlineData(Material.Bronze, 0.75f)]
    [InlineData(Material.Iron, 1f)]
    [InlineData(Material.Steel, 1.5f)]
    public void GetMaterialMultiplier_ReturnsTheMaterialMultiplier(Material material, float expected)
    {
        Assert.Equal(expected, material.GetMaterialMultiplier());
    }

    [Fact]
    public void GetMaterialMultiplier_UnknownMaterial_Throws()
    {
        Assert.Throws<Exception>(() => ((Material)999).GetMaterialMultiplier());
    }

    [Theory]
    [InlineData(Fabric.Cloth, 0.5f)]
    [InlineData(Fabric.Leather, 1f)]
    [InlineData(Fabric.Hardleather, 1.5f)]
    public void GetFabricMultiplier_ReturnsTheFabricMultiplier(Fabric fabric, float expected)
    {
        Assert.Equal(expected, fabric.GetFabricMultiplier());
    }

    [Fact]
    public void GetFabricMultiplier_UnknownFabric_Throws()
    {
        Assert.Throws<Exception>(() => ((Fabric)999).GetFabricMultiplier());
    }

    public static TheoryData<Type> ItemTypesMadeOfSomething
    {
        get
        {
            TheoryData<Type> data = new TheoryData<Type>();
            foreach (Type type in DemoItems.ConcreteTypes().Where(x => x.IsAssignableTo(typeof(MadeOfMaterial)) || x.IsAssignableTo(typeof(MadeOfFabric))))
            {
                data.Add(type);
            }
            return data;
        }
    }

    [Theory]
    [MemberData(nameof(ItemTypesMadeOfSomething))]
    public void BetterMaterialsAndFabrics_AreAlwaysMoreValuable(Type itemType)
    {
        List<object> madeOf = itemType.IsAssignableTo(typeof(MadeOfMaterial))
            ? Enum.GetValues<Material>().OrderBy(x => x.GetMaterialMultiplier()).Cast<object>().ToList()
            : Enum.GetValues<Fabric>().OrderBy(x => x.GetFabricMultiplier()).Cast<object>().ToList();

        List<int> values = madeOf.Select(x => ((Item)Activator.CreateInstance(itemType, Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), x)).Value).ToList();

        Assert.All(values.Zip(values.Skip(1)), x => Assert.True(x.First < x.Second, $"{itemType.Name} is worth {string.Join(", ", values)}"));
    }
}
