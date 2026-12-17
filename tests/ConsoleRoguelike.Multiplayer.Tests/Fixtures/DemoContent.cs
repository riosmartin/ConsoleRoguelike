using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Fabrics;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Blueprints;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Items.Enchantments;
using System.Reflection;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Multiplayer.Tests.Fixtures;

/// <summary>
/// The Demo content: its assembly, its concrete types, its items created with the constructor their blueprint uses, and registries.
/// </summary>
public static class DemoContent
{
    public static Assembly Assembly => typeof(Hero).Assembly;

    public static GameTypeNames TypeNames => new GameTypeNames(Assembly);

    public static IEnumerable<Type> ConcreteTypes<T>()
    {
        return Assembly.GetTypes().Where(x => typeof(T).IsAssignableFrom(x) && !x.IsAbstract && x.IsClass).OrderBy(x => x.Name);
    }

    public static Item CreateItem(Type itemType)
    {
        if (typeof(MadeOfMaterial).IsAssignableFrom(itemType))
            return (Item)Activator.CreateInstance(itemType, Guid.NewGuid(), new ItemCondition(50), new ItemQuality(50), Material.Steel);
        if (typeof(MadeOfFabric).IsAssignableFrom(itemType))
            return (Item)Activator.CreateInstance(itemType, Guid.NewGuid(), new ItemCondition(50), new ItemQuality(50), Fabric.Cloth);
        return (Item)Activator.CreateInstance(itemType, Guid.NewGuid(), new ItemCondition(50), new ItemQuality(50));
    }

    public static WorldProperties CreateProperties()
    {
        return new WorldProperties(new CharacterAbilities(ConcreteTypes<CharacterAbility>().ToDictionary(x => x, x => (CharacterAbility)Activator.CreateInstance(x))),
                                   new ItemEnchantments(new List<ItemEnchantment>()),
                                   new List<Type>(),
                                   new Dictionary<Type, HumanoidBlueprint>(),
                                   new CraftingRecipes(ConcreteTypes<Recipe>().Select(x => (Recipe)Activator.CreateInstance(x))));
    }
}
