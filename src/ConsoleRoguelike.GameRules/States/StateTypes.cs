namespace ConsoleRoguelike.GameRules.States;

/// <summary>
/// Names types in captured states, and finds them again in the loaded assemblies.
/// </summary>
public static class StateTypes
{
    private static readonly Dictionary<string, Type> _types = new Dictionary<string, Type>();

    public static string GetName(Type type)
    {
        return type.FullName;
    }

    public static Type Resolve(string name)
    {
        lock (_types)
        {
            if (_types.TryGetValue(name, out Type cached))
                return cached;

            Type type = AppDomain.CurrentDomain.GetAssemblies()
                                               .Select(x => x.GetType(name))
                                               .FirstOrDefault(x => x is not null)
                        ?? throw new TypeLoadException($"The captured type {name} couldn't be found in the loaded assemblies");
            _types.Add(name, type);
            return type;
        }
    }
}
