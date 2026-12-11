using System.Reflection;

namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

/// <summary>
/// Generic checks for the immutable records (events, action results) whose constructors only assign and null-guard their arguments.
/// </summary>
public static class RecordConstructorAssertions
{
    public static TheoryData<Type> ConcreteSubtypesOf<TBase>(params Type[] excludedTypes)
    {
        TheoryData<Type> data = new TheoryData<Type>();
        IEnumerable<Type> types = typeof(TBase).Assembly.GetTypes()
                                                        .Where(x => x.IsSubclassOf(typeof(TBase)) && !x.IsAbstract && !excludedTypes.Contains(x))
                                                        .OrderBy(x => x.Name);
        foreach (Type type in types)
        {
            data.Add(type);
        }
        return data;
    }

    public static ConstructorInfo GetConstructor(Type type)
    {
        return Assert.Single(type.GetConstructors());
    }

    public static void AssertPropertiesMatchConstructorArguments(Type type)
    {
        ConstructorInfo constructor = GetConstructor(type);
        ParameterInfo[] parameters = constructor.GetParameters();
        object[] arguments = parameters.Select(x => TestValues.Create(x.ParameterType)).ToArray();

        object instance = constructor.Invoke(arguments);

        foreach (PropertyInfo property in type.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        {
            int parameterIndex = Array.FindIndex(parameters, x => string.Equals(x.Name, property.Name, StringComparison.OrdinalIgnoreCase));
            Assert.True(parameterIndex >= 0, $"{type.Name}.{property.Name} has no matching constructor parameter");
            Assert.Equal(arguments[parameterIndex], property.GetValue(instance));
        }
    }

    public static void AssertReferenceArgumentsAreNullGuarded(Type type, params Type[] nullableParameterTypes)
    {
        ConstructorInfo constructor = GetConstructor(type);
        ParameterInfo[] parameters = constructor.GetParameters();

        for (int i = 0; i < parameters.Length; i++)
        {
            if (parameters[i].ParameterType.IsValueType || nullableParameterTypes.Contains(parameters[i].ParameterType))
                continue;

            object[] arguments = parameters.Select(x => TestValues.Create(x.ParameterType)).ToArray();
            arguments[i] = null;

            TargetInvocationException exception = Assert.Throws<TargetInvocationException>(() => constructor.Invoke(arguments));
            ArgumentNullException argumentNullException = Assert.IsType<ArgumentNullException>(exception.InnerException);
            Assert.Equal(parameters[i].Name, argumentNullException.ParamName);
        }
    }
}
