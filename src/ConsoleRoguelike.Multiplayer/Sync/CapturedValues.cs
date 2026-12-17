using ConsoleRoguelike.GameRules.States;
using System.Collections;

namespace ConsoleRoguelike.Multiplayer.Sync;

/// <summary>
/// Compares captured values (<see cref="StateValues"/>), finds what changed between two captures of an entity, and applies those changes.
/// A change is a path of dictionary keys joined by dots (<c>"resources.Hp"</c>) and the new value there. Nested dictionaries with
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
            //The collections captures are made of, compared in place. Any other is compared in general.
            case Dictionary<string, object> firstEntries when second is Dictionary<string, object> secondEntries:
                return AreEntriesEqual(firstEntries, secondEntries);
            case List<object> firstList when second is List<object> secondList:
                return AreItemsEqual(firstList, secondList);
            case IDictionary firstDictionary when second is IDictionary secondDictionary:
                return AreDictionariesEqual(firstDictionary, secondDictionary);
            case ValueState firstState when second is ValueState secondState:
                return firstState.Type == secondState.Type && AreEqual(firstState.Arguments, secondState.Arguments);
            case IEnumerable firstEnumerable when first is not string && second is IEnumerable secondEnumerable && second is not string:
                return AreItemsEqual(firstEnumerable.Cast<object>().ToList(), secondEnumerable.Cast<object>().ToList());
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

    private static bool AreEntriesEqual(Dictionary<string, object> first, Dictionary<string, object> second)
    {
        if (first.Count != second.Count)
            return false;

        foreach (KeyValuePair<string, object> entry in first)
        {
            if (!second.TryGetValue(entry.Key, out object value) || !AreEqual(entry.Value, value))
                return false;
        }
        return true;
    }

    private static bool AreDictionariesEqual(IDictionary first, IDictionary second)
    {
        return first.Count == second.Count && first.Keys.Cast<object>().All(key => second.Contains(key) && AreEqual(first[key], second[key]));
    }

    private static bool AreItemsEqual(List<object> first, List<object> second)
    {
        if (first.Count != second.Count)
            return false;

        for (int i = 0; i < first.Count; i++)
        {
            if (!AreEqual(first[i], second[i]))
                return false;
        }
        return true;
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
