using ConsoleRoguelike.Demo.Items.Fabrics;

namespace ConsoleRoguelike.Demo.Items.Fabrics;

public enum Fabric
{
    Cloth,
    Leather,
    Hardleather,
    ElegantLeather,
    MagicLeather

}

public static class FabricExtensions
{
    public static float GetFabricMultiplier(this Fabric material)
    {
        return material switch
        {
            Fabric.Cloth => 0.5f,
            Fabric.Leather => 1f,
            Fabric.Hardleather => 1.5f,
            Fabric.ElegantLeather => 2f,
            Fabric.MagicLeather => 2.5f,
            _ => throw new Exception($"Fabric {material} not found"),
        };
    }
}