namespace ConsoleRoguelike.Demo.Tests.Fixtures;

/// <summary>
/// Exposes the <see cref="BaseManaPotion"/> constructor with an arbitrary resource, to test its validation.
/// </summary>
public class TestManaPotion : BaseManaPotion
{
    public TestManaPotion(CharacterResource manaType) : base(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), manaType)
    {

    }

    public TestManaPotion(List<CharacterResource> manaTypes) : base(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), manaTypes)
    {

    }
}
