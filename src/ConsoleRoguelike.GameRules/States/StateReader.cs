namespace ConsoleRoguelike.GameRules.States;

/// <summary>
/// Reads the captured values of an entity, converted back to the requested types. Names are case insensitive, so they also match
/// constructor parameters.
/// </summary>
public class StateReader
{
    private readonly Dictionary<string, object> _values;
    private readonly StateResolver _resolver;

    public Guid Id { get; }

    public StateReader(Guid id, IReadOnlyDictionary<string, object> values, StateResolver resolver)
    {
        Id = id;
        _values = new Dictionary<string, object>(values ?? throw new ArgumentNullException(nameof(values)), StringComparer.OrdinalIgnoreCase);
        _resolver = resolver ?? throw new ArgumentNullException(nameof(resolver));
    }

    public bool Has(string key)
    {
        return _values.ContainsKey(key);
    }

    public T Read<T>(string key)
    {
        return (T)Read(key, typeof(T));
    }

    public object Read(string key, Type type)
    {
        if (!_values.TryGetValue(key, out object value))
            throw new KeyNotFoundException($"The captured state has no value '{key}'");

        return StateValues.Restore(value, type, _resolver);
    }
}
