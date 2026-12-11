namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

public class TestHumanoidBlueprint : HumanoidBlueprint
{
    public TestHumanoidBlueprint(Type humanoidType, List<BlueprintExecutor> startingItems) : base(humanoidType, startingItems)
    {

    }
}

/// <summary>
/// Blueprint that always builds the given items, in order.
/// </summary>
public class FixedItemBlueprint : ItemBlueprint
{
    private readonly Func<Item> _factory;

    public FixedItemBlueprint(Func<Item> factory)
    {
        _factory = factory;
    }

    public Item Build(World world)
    {
        return _factory();
    }
}
