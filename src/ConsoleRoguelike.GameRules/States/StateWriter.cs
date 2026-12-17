using ConsoleRoguelike.GameRules.Shared;

namespace ConsoleRoguelike.GameRules.States;

/// <summary>
/// Collects the values an entity captures. Every value is turned into its captured form (<see cref="StateValues.Capture"/>),
/// and every entity it references is reported, so it can be captured too.
/// </summary>
public class StateWriter
{
    private readonly Dictionary<string, object> _values = new Dictionary<string, object>();
    private readonly Action<Entity> _onEntityReferenced;

    public IReadOnlyDictionary<string, object> Values => _values;

    public StateWriter(Action<Entity> onEntityReferenced = null)
    {
        _onEntityReferenced = onEntityReferenced;
    }

    public void Write(string key, object value)
    {
        if (_values.ContainsKey(key))
            throw new ArgumentException($"The value '{key}' was already written", nameof(key));

        _values.Add(key, StateValues.Capture(value, _onEntityReferenced));
    }

    //The dictionary itself, not a copy, for the capture that created the writer and doesn't write with it again.
    internal Dictionary<string, object> TakeValues()
    {
        return _values;
    }
}
