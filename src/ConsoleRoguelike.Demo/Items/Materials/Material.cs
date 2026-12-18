using System.Runtime.CompilerServices;

namespace ConsoleRoguelike.Demo.Items.Materials;

public enum Material
{
    Wood,
    Iron,
    Steel,
    Bronze,
}

public static class MaterialExtensions
{
    public static float GetMaterialMultiplier(this Material material)
    {
        return material switch
        {
            Material.Wood => 0.5f,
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
            Material.Wood => 0,
            Material.Bronze => 5,
            Material.Iron => 10,
            Material.Steel => 20,
            _ => throw new ArgumentOutOfRangeException(nameof(material)),
        };
    }
}



