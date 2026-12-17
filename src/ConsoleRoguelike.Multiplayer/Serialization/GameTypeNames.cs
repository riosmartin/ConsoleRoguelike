using ConsoleRoguelike.GameRules.States;
using ConsoleRoguelike.GameRules.Worlds;
using System.Collections.Concurrent;
using System.Reflection;

namespace ConsoleRoguelike.Multiplayer.Serialization;

/// <summary>
/// Shortens type names on the wire: a type of the game's assemblies (GameRules and the given content assemblies, such as Demo)
/// is written by its simple name when no other type of those assemblies has it, and by its full name otherwise.
/// The server and the clients run the same build, so they agree on which names are unique.
/// </summary>
public class GameTypeNames
{
    private readonly Dictionary<string, Type> _uniqueTypes = new Dictionary<string, Type>();
    //Every captured value object is written with its name, from the server's and the clients' threads.
    private readonly ConcurrentDictionary<string, string> _shortNames = new ConcurrentDictionary<string, string>();

    public GameTypeNames(params Assembly[] contentAssemblies)
    {
        IEnumerable<Type> types = contentAssemblies.Append(typeof(World).Assembly)
                                                   .Distinct()
                                                   .SelectMany(x => x.GetTypes())
                                                   .Where(x => !x.IsNested);
        foreach (IGrouping<string, Type> group in types.GroupBy(x => x.Name).Where(x => x.Count() == 1))
        {
            _uniqueTypes.Add(group.Key, group.Single());
        }
    }

    public string Shorten(string fullName)
    {
        return _shortNames.GetOrAdd(fullName, FindShortName);
    }

    private string FindShortName(string fullName)
    {
        Type type = StateTypes.Resolve(fullName);
        return _uniqueTypes.TryGetValue(type.Name, out Type uniqueType) && uniqueType == type ? type.Name : fullName;
    }

    public string Expand(string name)
    {
        if (name.Contains('.'))
            return name;

        return _uniqueTypes.TryGetValue(name, out Type type) ? StateTypes.GetName(type) : throw new TypeLoadException($"No game type is called {name}");
    }
}
