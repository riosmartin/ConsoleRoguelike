using ConsoleRoguelike.GameRules.States;
using System.Collections;

namespace ConsoleRoguelike.Multiplayer.Sync;

/// <summary>
/// Compares captured values (<see cref="StateValues"/>), finds what changed between two captures of an entity, and applies those changes.
/// A change is a path of dictionary keys joined by dots (<c>"resources.Sp"</c>) and the new value there. Nested dictionaries with
/// the same keys are compared entry by entry; anything else that differs is replaced whole.
/// </summary>
public static class CapturedValues
{
    public static bool AreEqual(object first, object second)
    {
        if (first is null || second is null)
            return first is null && second is null;

        switch (first)
        {
            case IDictionary firstDictionary when second is IDictionary secondDictionary:
                return firstDictionary.Count == secondDictionary.Count
                       && firstDictionary.Keys.Cast<object>().All(key => secondDictionary.Contains(key) && AreEqual(firstDictionary[key], secondDictionary[key]));
            case ValueState firstState when second is ValueState secondState:
                return firstState.Type == secondState.Type && AreEqual(firstState.Arguments, secondState.Arguments);
            case IEnumerable firstEnumerable when first is not string && second is IEnumerable secondEnumerable && second is not string:
                List<object> firstItems = firstEnumerable.Cast<object>().ToList();
                List<object> secondItems = secondEnumerable.Cast<object>().ToList();
                return firstItems.Count == secondItems.Count && firstItems.Zip(secondItems).All(x => AreEqual(x.First, x.Second));
            default:
                return first.Equals(second);
        }
    }

    /// <summary>
    /// The values of <paramref name="after"/> that are different in <paramref name="before"/>, by path.
    /// </summary>
    public static Dictionary<string, object> Diff(IReadOnlyDictionary<string, object> before, IReadOnlyDictionary<string, object> after)
    {
        Dictionary<string, object> changes = new Dictionary<string, object>();
        DiffInto(before, after, string.Empty, changes);
        return changes;
    }

    /// <summary>
    /// Sets each changed value at its path.
    /// </summary>
    public static void Apply(Dictionary<string, object> values, IReadOnlyDictionary<string, object> changes)
    {
        foreach (KeyValuePair<string, object> change in changes)
        {
            string[] keys = change.Key.Split('.');
            Dictionary<string, object> current = values;
            foreach (string key in keys.SkipLast(1))
            {
                current = current[key] as Dictionary<string, object> ?? throw new InvalidOperationException($"The change {change.Key} goes through a value that isn't a dictionary");
            }
            current[keys.Last()] = change.Value;
        }
    }

    private static void DiffInto(IReadOnlyDictionary<string, object> before, IReadOnlyDictionary<string, object> after, string prefix, Dictionary<string, object> changes)
    {
        foreach (KeyValuePair<string, object> entry in after)
        {
            string path = prefix + entry.Key;
            if (!before.TryGetValue(entry.Key, out object previous))
            {
                changes[path] = entry.Value;
            }
            else if (!AreEqual(previous, entry.Value))
            {
                if (previous is Dictionary<string, object> previousDictionary && entry.Value is Dictionary<string, object> dictionary
                    && previousDictionary.Count == dictionary.Count && previousDictionary.Keys.All(dictionary.ContainsKey))
                    DiffInto(previousDictionary, dictionary, path + ".", changes);
                else
                    changes[path] = entry.Value;
            }
        }
    }
}
