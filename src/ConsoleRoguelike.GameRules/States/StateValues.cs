using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Conversations;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Shared;
using System.Collections;
using System.Collections.Concurrent;
using System.Globalization;
using System.Reflection;

namespace ConsoleRoguelike.GameRules.States;

/// <summary>
/// Turns values into their captured form and back. The captured form only has:
/// <list type="bullet">
/// <item>Numbers, strings, booleans, enums, <see cref="Guid"/>s and <see cref="Point"/>s, as they are.</item>
/// <item><see cref="EntityReference"/>s for entities and <see cref="MapReference"/>s for maps, which are resolved when restoring.</item>
/// <item>Lists, and dictionaries with string keys (enum keys become their names).</item>
/// <item><see cref="ValueState"/>s for any other object: a value object created again through the public constructor whose parameters
/// all match public properties of the same name (the arguments are read from those properties). A <see cref="Dialog"/> also keeps its page.</item>
/// </list>
/// Restoring accepts both the captured values themselves and the looser ones that come back from a text format
/// (other number types, enum names, Guid strings, points as a list of two numbers), and converts them to the requested type.
/// </summary>
public static class StateValues
{
    private const BindingFlags PropertyFlags = BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase;
    //What to read of each type of value object, found once. The server's and the clients' threads capture at the same time.
    private static readonly ConcurrentDictionary<Type, (string Name, PropertyInfo Property)[]> _arguments = new ConcurrentDictionary<Type, (string Name, PropertyInfo Property)[]>();

    public static object Capture(object value, Action<Entity> onEntityReferenced = null)
    {
        switch (value)
        {
            case null:
                return null;
            case string or bool or int or long or float or double or Guid or Point or Enum:
                return value;
            case EntityReference or MapReference or ValueState:
                return value;
            case Entity entity:
                onEntityReferenced?.Invoke(entity);
                return new EntityReference(entity.Id);
            case TileMap map:
                return new MapReference(map.Id);
            case Dialog dialog:
                return new ValueState(StateTypes.GetName(typeof(Dialog)), new Dictionary<string, object>
                {
                    { "interlocutor", Capture(dialog.Interlocutor, onEntityReferenced) },
                    { "currentPage", Capture(dialog.CurrentPage, onEntityReferenced) },
                });
            case IDictionary dictionary:
                return CaptureDictionary(dictionary, onEntityReferenced);
            case IEnumerable enumerable:
                return CaptureCollection(enumerable, onEntityReferenced);
            default:
                return CaptureValueObject(value, onEntityReferenced);
        }
    }

    public static object Restore(object value, Type type, StateResolver resolver)
    {
        Type underlyingType = Nullable.GetUnderlyingType(type);
        if (underlyingType is not null)
            return value is null ? null : Restore(value, underlyingType, resolver);

        if (value is null)
            return type.IsValueType ? Activator.CreateInstance(type) : null;

        switch (value)
        {
            case EntityReference reference:
                return Expect(resolver.ResolveEntity(reference.Id), type);
            case MapReference reference:
                return Expect(resolver.ResolveMap(reference.Id), type);
            case ValueState state:
                return Expect(RestoreValueObject(state, resolver), type);
        }

        if (type == typeof(object))
            return value;
        if (type.IsEnum)
            return value is string name ? Enum.Parse(type, name) : Enum.ToObject(type, value);
        if (type == typeof(Guid))
            return value is Guid guid ? guid : Guid.Parse((string)value);
        if (type == typeof(string))
            return Convert.ToString(value, CultureInfo.InvariantCulture);
        if (type.IsPrimitive)
            return Convert.ChangeType(value, type, CultureInfo.InvariantCulture);
        if (type == typeof(Point) && value is IList { Count: 2 } coordinates)
            return new Point(Convert.ToInt32(coordinates[0], CultureInfo.InvariantCulture), Convert.ToInt32(coordinates[1], CultureInfo.InvariantCulture));
        if (value is IDictionary dictionary && TryGetDictionaryTypes(type, out Type keyType, out Type valueType))
            return RestoreDictionary(dictionary, keyType, valueType, resolver);
        if (value is IEnumerable enumerable && value is not string && TryGetElementType(type, out Type elementType))
            return RestoreCollection(enumerable, type, elementType, resolver);

        return Expect(value, type);
    }

    private static Dictionary<string, object> CaptureDictionary(IDictionary dictionary, Action<Entity> onEntityReferenced)
    {
        Dictionary<string, object> captured = new Dictionary<string, object>(dictionary.Count);
        //Not a foreach, which would box every entry.
        IDictionaryEnumerator entries = dictionary.GetEnumerator();
        while (entries.MoveNext())
        {
            captured.Add(CaptureKey(entries.Key), Capture(entries.Value, onEntityReferenced));
        }
        return captured;
    }

    //A loop, as a lambda would allocate its closure in every capture.
    private static List<object> CaptureCollection(IEnumerable enumerable, Action<Entity> onEntityReferenced)
    {
        List<object> captured = new List<object>(enumerable is ICollection collection ? collection.Count : 0);
        foreach (object element in enumerable)
        {
            captured.Add(Capture(element, onEntityReferenced));
        }
        return captured;
    }

    private static string CaptureKey(object key)
    {
        return key switch
        {
            string text => text,
            Enum or Guid => key.ToString(),
            int number => number.ToString(CultureInfo.InvariantCulture),
            _ => throw new NotSupportedException($"Dictionaries with {key.GetType().Name} keys can't be captured"),
        };
    }

    private static object RestoreKey(object key, Type keyType, StateResolver resolver)
    {
        if (key is not string text)
            return Restore(key, keyType, resolver);
        if (keyType.IsEnum)
            return Enum.Parse(keyType, text);
        if (keyType == typeof(Guid))
            return Guid.Parse(text);
        if (keyType == typeof(int))
            return int.Parse(text, CultureInfo.InvariantCulture);
        return text;
    }

    private static ValueState CaptureValueObject(object value, Action<Entity> onEntityReferenced)
    {
        Type type = value.GetType();
        (string Name, PropertyInfo Property)[] captured = _arguments.GetOrAdd(type, x => FindArguments(x));

        Dictionary<string, object> arguments = new Dictionary<string, object>(captured.Length);
        foreach ((string name, PropertyInfo property) in captured)
        {
            arguments.Add(name, Capture(property.GetValue(value), onEntityReferenced));
        }

        return new ValueState(StateTypes.GetName(type), arguments);
    }

    private static (string Name, PropertyInfo Property)[] FindArguments(Type type)
    {
        ConstructorInfo constructor = FindConventionConstructor(type)
                                      ?? throw new NotSupportedException($"{type.Name} can't be captured: it needs a public constructor whose parameters all match public properties of the same name");

        return constructor.GetParameters().Select(x => (x.Name, GetProperty(type, x.Name))).ToArray();
    }

    private static object RestoreValueObject(ValueState state, StateResolver resolver)
    {
        Type type = StateTypes.Resolve(state.Type);
        Dictionary<string, object> arguments = new Dictionary<string, object>(state.Arguments, StringComparer.OrdinalIgnoreCase);

        if (type == typeof(Dialog))
        {
            Dialog dialog = new Dialog((Character)Restore(arguments["interlocutor"], typeof(Character), resolver));
            dialog.SetPage((ConversationPage)Restore(arguments["currentPage"], typeof(ConversationPage), resolver), new EventBag());
            return dialog;
        }

        ConstructorInfo constructor = type.GetConstructors()
                                          .FirstOrDefault(x => x.GetParameters().Length == arguments.Count && x.GetParameters().All(parameter => arguments.ContainsKey(parameter.Name)))
                                      ?? throw new NotSupportedException($"{type.Name} has no public constructor with the parameters {string.Join(", ", arguments.Keys)}");

        object[] values = constructor.GetParameters().Select(x => Restore(arguments[x.Name], x.ParameterType, resolver)).ToArray();
        return constructor.Invoke(values);
    }

    private static ConstructorInfo FindConventionConstructor(Type type)
    {
        return type.GetConstructors()
                   .OrderByDescending(x => x.GetParameters().Length)
                   .FirstOrDefault(x => x.GetParameters().All(parameter => GetProperty(type, parameter.Name) is not null));
    }

    private static PropertyInfo GetProperty(Type type, string name)
    {
        //Several matches are possible when a property hides a base one: the most derived one is first.
        return type.GetProperties(PropertyFlags).FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase) && x.CanRead && x.GetIndexParameters().Length == 0);
    }

    private static object Expect(object value, Type type)
    {
        if (value is not null && !type.IsInstanceOfType(value))
            throw new InvalidCastException($"The captured {value.GetType().Name} can't be restored as {type.Name}");

        return value;
    }

    private static bool TryGetDictionaryTypes(Type type, out Type keyType, out Type valueType)
    {
        Type dictionaryType = type.IsGenericType && (type.GetGenericTypeDefinition() == typeof(Dictionary<,>)
                                                     || type.GetGenericTypeDefinition() == typeof(IDictionary<,>)
                                                     || type.GetGenericTypeDefinition() == typeof(IReadOnlyDictionary<,>))
                              ? type
                              : null;
        keyType = dictionaryType?.GetGenericArguments()[0];
        valueType = dictionaryType?.GetGenericArguments()[1];
        return dictionaryType is not null;
    }

    private static object RestoreDictionary(IDictionary dictionary, Type keyType, Type valueType, StateResolver resolver)
    {
        IDictionary restored = (IDictionary)Activator.CreateInstance(typeof(Dictionary<,>).MakeGenericType(keyType, valueType));
        foreach (DictionaryEntry entry in dictionary)
        {
            restored.Add(RestoreKey(entry.Key, keyType, resolver), Restore(entry.Value, valueType, resolver));
        }
        return restored;
    }

    private static bool TryGetElementType(Type type, out Type elementType)
    {
        if (type.IsArray)
        {
            elementType = type.GetElementType();
            return true;
        }

        Type[] collectionTypes = { typeof(List<>), typeof(IList<>), typeof(ICollection<>), typeof(IEnumerable<>), typeof(IReadOnlyList<>), typeof(IReadOnlyCollection<>), typeof(HashSet<>) };
        bool isCollection = type.IsGenericType && collectionTypes.Contains(type.GetGenericTypeDefinition());
        elementType = isCollection ? type.GetGenericArguments()[0] : null;
        return isCollection;
    }

    private static object RestoreCollection(IEnumerable enumerable, Type type, Type elementType, StateResolver resolver)
    {
        IList list = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(elementType));
        foreach (object element in enumerable)
        {
            list.Add(Restore(element, elementType, resolver));
        }

        if (type.IsArray)
        {
            Array array = Array.CreateInstance(elementType, list.Count);
            list.CopyTo(array, 0);
            return array;
        }

        if (type.IsGenericType && type.GetGenericTypeDefinition() == typeof(HashSet<>))
            return Activator.CreateInstance(type, list);

        return list;
    }
}
