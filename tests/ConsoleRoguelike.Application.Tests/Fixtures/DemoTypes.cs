using System.Reflection;
using System.Runtime.CompilerServices;
using ConsoleRoguelike.Demo.Characters;

namespace ConsoleRoguelike.Application.Tests.Fixtures;

/// <summary>
/// Discovers the concrete content types defined in the Demo assembly, which is where every
/// type-keyed identity (items, abilities, inhabitants, conversations...) is resolved.
/// </summary>
public static class DemoTypes
{
    public static Assembly DemoAssembly => typeof(Hero).Assembly;

    public static TheoryData<Type> ConcreteTypesOf<TBase>(params Type[] excludedTypes)
    {
        TheoryData<Type> data = new TheoryData<Type>();
        IEnumerable<Type> types = DemoAssembly.GetTypes()
                                              .Where(x => typeof(TBase).IsAssignableFrom(x) && x.IsClass && !x.IsAbstract && !excludedTypes.Contains(x))
                                              .OrderBy(x => x.Name);
        foreach (Type type in types)
        {
            data.Add(type);
        }
        return data;
    }

    /// <summary>
    /// Creates an instance without running its constructor. Enough for lookups that only use the runtime type.
    /// </summary>
    public static T CreateUninitialized<T>(Type type)
    {
        return (T)RuntimeHelpers.GetUninitializedObject(type);
    }
}
