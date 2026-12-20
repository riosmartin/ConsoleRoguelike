using System.Runtime.CompilerServices;

namespace ConsoleRoguelike.Demo.Items.Materials;

public enum Material
{
    Iron = 1,
    Steel = 2,
    Bronze = 3,
}

public static class MaterialExtensions
{
    public static float GetMaterialMultiplier(this Material material)
    {
        return material switch
        {
            Material.Iron => 1f,
            Material.Steel => 1.5f,
            Material.Bronze => 0.75f,
            _ => throw new Exception($"Material {material} not found"),
        };
    }

    public static int GetGatheringBonus(this Material material)
    {
        return material switch
        {
            Material.Bronze => 5,
            Material.Iron => 10,
            Material.Steel => 20,
            _ => throw new ArgumentOutOfRangeException(nameof(material)),
        };
    }
}



