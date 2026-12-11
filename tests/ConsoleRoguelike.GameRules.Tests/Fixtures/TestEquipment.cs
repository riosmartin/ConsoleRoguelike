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
