namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

public class TestProduct : BaseItem
{
    public TestProduct(Guid id, ItemCondition condition, ItemQuality quality) : base(id, ItemCategory.Misc, condition, quality, 1f, 10)
    {

    }
}

/// <summary>
/// The group of the test ingredients.
/// </summary>
public interface TestGroup
{

}

public class TestIngredient : BaseItem, TestGroup
{
    public TestIngredient(int value = 10, int condition = 0, int quality = 0)
        : base(Guid.NewGuid(), ItemCategory.Misc, new ItemCondition(condition), new ItemQuality(quality), 1f, value)
    {

    }
}

public class OtherTestIngredient : BaseItem, TestGroup
{
    public OtherTestIngredient(int value = 10, int condition = 0, int quality = 0)
        : base(Guid.NewGuid(), ItemCategory.Misc, new ItemCondition(condition), new ItemQuality(quality), 1f, value)
    {

    }
}

public class TestContainerItem : BaseItem
{
    public TestContainerItem() : base(Guid.NewGuid(), ItemCategory.Misc, new ItemCondition(100), new ItemQuality(100), 1f, 10)
    {

    }
}

public class TestEquippableIngredient : BaseEquipment, TestGroup
{
    public TestEquippableIngredient() : base(Guid.NewGuid(), ItemCategory.Misc, new ItemCondition(0), new ItemQuality(0), 1f, 1, new[] { BodyPart.OffHand })
    {

    }
}
