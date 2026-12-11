using System.Reflection;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.Demo.Items.Materials;

namespace ConsoleRoguelike.Application.Tests.Fixtures;

/// <summary>
/// Creates real Demo items through their constructor, which always has the shape
/// (Guid, ItemCondition, ItemQuality[, Material | Fabric]).
/// </summary>
public static class DemoItemFactory
{
    public static Item Create(Type itemType, int condition = 50, int quality = 50, Material material = Material.Iron, Fabric fabric = Fabric.Leather)
    {
        ConstructorInfo constructor = itemType.GetConstructors().Single();
        object[] arguments = constructor.GetParameters().Select(x => CreateArgument(x.ParameterType, condition, quality, material, fabric)).ToArray();
        return (Item)constructor.Invoke(arguments);
    }

    private static object CreateArgument(Type type, int condition, int quality, Material material, Fabric fabric)
    {
        if (type == typeof(Guid))
            return Guid.NewGuid();
        if (type == typeof(ItemCondition))
            return new ItemCondition(condition);
        if (type == typeof(ItemQuality))
            return new ItemQuality(quality);
        if (type == typeof(Material))
            return material;
        if (type == typeof(Fabric))
            return fabric;

        throw new NotSupportedException($"No item constructor argument defined for {type.Name}");
    }
}
