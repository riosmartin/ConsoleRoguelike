using ConsoleRoguelike.Demo.Inhabitants.Campfires;
using System.Reflection;

namespace ConsoleRoguelike.Demo.Tests.Events;

/// <summary>
/// Generic constructor checks for every event record declared in the Demo module.
/// </summary>
public class DemoEventRecordsTests
{
    public static TheoryData<Type> EventTypes()
    {
        TheoryData<Type> data = new TheoryData<Type>();
        foreach (Type type in typeof(Hero).Assembly.GetTypes().Where(x => x.IsSubclassOf(typeof(Event)) && !x.IsAbstract).OrderBy(x => x.Name))
        {
            data.Add(type);
        }
        return data;
    }

    private static object CreateValue(Type type)
    {
        if (type == typeof(Character) || type == typeof(TileInhabitant))
            return TestCharacters.CreateCitizen();
        if (type == typeof(Signpost))
            return new Signpost(Guid.NewGuid(), SignpostMessage.RickardsArmory);
        if (type == typeof(Campfire))
            return new Campfire(Guid.NewGuid(), Campfire.DurationRounds);
        if (type == typeof(Item))
            return new Apple(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0));
        if (type == typeof(BaseBerry))
            return new RedBerry(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0));
        if (type == typeof(BasePotion))
            return new RedPotion(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0));
        if (type == typeof(AttackResult))
            return new AttackResult(5);
        if (type == typeof(DealDamageOnHitEffect))
            return new DealDamageOnHitEffect(DamageType.Magical, 3);
        if (type == typeof(Dictionary<CharacterResource, int>))
            return new Dictionary<CharacterResource, int> { { CharacterResource.RedMana, 7 } };
        if (type == typeof(List<Item>))
            return new List<Item> { new Apple(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0)) };
        if (type == typeof(List<PlayerCharacter>))
            return new List<PlayerCharacter> { TestCharacters.CreateHero() };
        if (type == typeof(List<Point>))
            return new List<Point> { new Point(3, 4) };
        if (type == typeof(Point))
            return new Point(3, 4);
        if (type == typeof(int))
            return 7;
        if (type.IsEnum)
            return Enum.GetValues(type).GetValue(1);

        throw new NotSupportedException($"No test value defined for {type.Name}");
    }

    [Fact]
    public void EveryDemoEventIsCovered()
    {
        Assert.Equal(18, EventTypes().Count<object[]>());
    }

    [Theory]
    [MemberData(nameof(EventTypes))]
    public void Constructor_ExposesEveryArgumentThroughItsProperty(Type eventType)
    {
        ConstructorInfo constructor = Assert.Single(eventType.GetConstructors());
        ParameterInfo[] parameters = constructor.GetParameters();
        object[] arguments = parameters.Select(x => CreateValue(x.ParameterType)).ToArray();

        object instance = constructor.Invoke(arguments);

        foreach (PropertyInfo property in eventType.GetProperties(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
        {
            // Match by name, or by type when the parameter is named differently (e.g. dealDamageOnHitEffect -> OnHitEffect).
            int index = Array.FindIndex(parameters, x => string.Equals(x.Name, property.Name, StringComparison.OrdinalIgnoreCase));
            if (index < 0)
                index = Array.FindIndex(parameters, x => x.ParameterType == property.PropertyType && parameters.Count(y => y.ParameterType == property.PropertyType) == 1);
            Assert.True(index >= 0, $"{eventType.Name}.{property.Name} has no matching constructor parameter");
            Assert.Equal(arguments[index], property.GetValue(instance));
        }
    }

    [Theory]
    [MemberData(nameof(EventTypes))]
    public void Constructor_NullReferenceArgument_ThrowsArgumentNullException(Type eventType)
    {
        ConstructorInfo constructor = Assert.Single(eventType.GetConstructors());
        ParameterInfo[] parameters = constructor.GetParameters();

        for (int i = 0; i < parameters.Length; i++)
        {
            if (parameters[i].ParameterType.IsValueType ||
                eventType.Name == "IceBoltAbilityEvent" && parameters[i].Name is "target" or "attackResult")
                continue;

            object[] arguments = parameters.Select(x => CreateValue(x.ParameterType)).ToArray();
            arguments[i] = null;

            TargetInvocationException exception = Assert.Throws<TargetInvocationException>(() => constructor.Invoke(arguments));
            ArgumentNullException argumentNullException = Assert.IsType<ArgumentNullException>(exception.InnerException);
            Assert.Equal(parameters[i].Name, argumentNullException.ParamName);
        }
    }
}
