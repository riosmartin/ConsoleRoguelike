namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

/// <summary>
/// Equipment with no other behaviour than its mutators.
/// </summary>
public class TestEquipment : BaseEquipment
{
    public TestEquipment(params BodyPart[] bodyParts) : base(Guid.NewGuid(), ItemCategory.Misc, new ItemCondition(50), new ItemQuality(50), 1f, 10, bodyParts)
    {

    }

}

/// <summary>
/// Equipment of the main hand that occupies both.
/// </summary>
public class TestTwoHandedEquipment : TestEquipment
{
    public override bool IsTwoHanded => true;

    public TestTwoHandedEquipment() : base(BodyPart.MainHand)
    {

    }
}
