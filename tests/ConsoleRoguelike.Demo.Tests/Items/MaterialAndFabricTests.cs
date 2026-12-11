using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.Demo.Items.Materials;

namespace ConsoleRoguelike.Demo.Tests.Items;

public class MaterialAndFabricTests
{
    [Theory]
    [InlineData(Material.Wood, 0.5f)]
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
}
