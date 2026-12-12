namespace ConsoleRoguelike.Demo.Tests.Fixtures;

/// <summary>
/// Every concrete Demo item type, and a way to create any of them with the constructor its blueprint uses.
/// </summary>
public static class DemoItems
{
    public static IEnumerable<Type> ConcreteTypes()
    {
        return typeof(Hero).Assembly.GetTypes().Where(x => typeof(Item).IsAssignableFrom(x) && !x.IsAbstract && x.IsClass).OrderBy(x => x.Name);
    }

    public static Item Create(Type itemType, int condition = 50, int quality = 50)
    {
        if (typeof(MadeOfMaterial).IsAssignableFrom(itemType))
            return (Item)Activator.CreateInstance(itemType, Guid.NewGuid(), new ItemCondition(condition), new ItemQuality(quality), Material.Iron);
        if (typeof(MadeOfFabric).IsAssignableFrom(itemType))
            return (Item)Activator.CreateInstance(itemType, Guid.NewGuid(), new ItemCondition(condition), new ItemQuality(quality), Fabric.Leather);
        return (Item)Activator.CreateInstance(itemType, Guid.NewGuid(), new ItemCondition(condition), new ItemQuality(quality));
    }
}
