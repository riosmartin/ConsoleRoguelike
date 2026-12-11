namespace ConsoleRoguelike.Application.Tests.Fixtures;

public static class TestItems
{
    public static BaseItem Create(int baseValue = 100, int condition = 0, int quality = 0, float weight = 1f, ItemCategory category = ItemCategory.Misc)
    {
        return new BaseItem(Guid.NewGuid(), category, new ItemCondition(condition), new ItemQuality(quality), weight, baseValue);
    }
}

/// <summary>
/// An item type different from <see cref="BaseItem"/>, used to test grouping and type-keyed lookups.
/// </summary>
public class OtherTestItem : BaseItem
{
    public OtherTestItem() : base(Guid.NewGuid(), ItemCategory.Valuable, new ItemCondition(50), new ItemQuality(50), 0.5f, 10)
    {

    }
}
