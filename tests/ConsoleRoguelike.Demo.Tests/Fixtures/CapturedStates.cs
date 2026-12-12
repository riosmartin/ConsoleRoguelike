using ConsoleRoguelike.GameRules.States;
using System.Collections;
using System.Reflection;

namespace ConsoleRoguelike.Demo.Tests.Fixtures;

/// <summary>
/// Round trips of captured states: capture, restore, capture the restored copy again, and compare both captures value by value.
/// </summary>
public static class CapturedStates
{
    /// <summary>
    /// Captures the entity and everything it references, and restores all of them.
    /// </summary>
    public static (List<EntityState> Captured, StateRestore Restore) CaptureAndRestore(Entity entity)
    {
        StateCapture capture = new StateCapture();
        capture.AddEntity(entity);
        List<EntityState> captured = capture.Entities.ToList();
        return (captured, new StateRestore(new List<MapState>(), captured));
    }

    /// <summary>
    /// Captures the restored copy of the entity again. It must be the same as the first capture.
    /// </summary>
    public static T AssertRoundTrip<T>(T entity) where T : Entity
    {
        (List<EntityState> captured, StateRestore restore) = CaptureAndRestore(entity);
        T restored = restore.GetEntity<T>(entity.Id);

        StateCapture recapture = new StateCapture();
        recapture.AddEntity(restored);

        Assert.False(ReferenceEquals(entity, restored), "The restored entity is the same instance");
        Assert.IsType(entity.GetType(), restored);
        AssertEqual(captured, recapture.Entities.ToList());
        return restored;
    }

    /// <summary>
    /// Compares two captured values recursively: dictionaries by key, lists and arrays in order, records property by property.
    /// </summary>
    public static void AssertEqual(object expected, object actual, string path = "state")
    {
        if (expected is null || actual is null)
        {
            Assert.True(expected is null && actual is null, $"{path}: expected {expected ?? "null"} but was {actual ?? "null"}");
            return;
        }

        Type type = expected.GetType();
        if (type.IsPrimitive || type.IsEnum || expected is string or Guid or Point or decimal)
        {
            Assert.True(expected.Equals(actual), $"{path}: expected {expected} but was {actual}");
            return;
        }

        if (expected is IDictionary expectedDictionary)
        {
            IDictionary actualDictionary = Assert.IsAssignableFrom<IDictionary>(actual);
            Assert.True(expectedDictionary.Count == actualDictionary.Count, $"{path}: expected {expectedDictionary.Count} entries but there were {actualDictionary.Count}");
            foreach (DictionaryEntry entry in expectedDictionary)
            {
                Assert.True(actualDictionary.Contains(entry.Key), $"{path}: missing key {entry.Key}");
                AssertEqual(entry.Value, actualDictionary[entry.Key], $"{path}.{entry.Key}");
            }
            return;
        }

        if (expected is IEnumerable expectedEnumerable)
        {
            List<object> expectedItems = expectedEnumerable.Cast<object>().ToList();
            List<object> actualItems = Assert.IsAssignableFrom<IEnumerable>(actual).Cast<object>().ToList();
            Assert.True(expectedItems.Count == actualItems.Count, $"{path}: expected {expectedItems.Count} elements but there were {actualItems.Count}");
            for (int i = 0; i < expectedItems.Count; i++)
            {
                AssertEqual(expectedItems[i], actualItems[i], $"{path}[{i}]");
            }
            return;
        }

        Assert.True(type == actual.GetType(), $"{path}: expected a {type.Name} but was a {actual.GetType().Name}");
        foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(x => x.GetIndexParameters().Length == 0))
        {
            AssertEqual(property.GetValue(expected), property.GetValue(actual), $"{path}.{property.Name}");
        }
    }
}
