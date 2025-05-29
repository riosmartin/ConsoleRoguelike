using System.Runtime.CompilerServices;

namespace ConsoleRoguelike.Demo.Items.Materials;

public enum Material
{
    Wood,
    Iron,
    Steel,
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
            _ => throw new Exception($"Material {material} not found"),
        };
    }
}



