namespace ConsoleRoguelike.Demo.Tests.Fixtures;

/// <summary>
/// Exposes the <see cref="BaseManaPotion"/> constructor with an arbitrary resource, to test its validation.
/// </summary>
public class TestManaPotion : BaseManaPotion
{
    public TestManaPotion(CharacterResource manaType) : base(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), manaType)
    {

    }

    //The one every item has, since the pools find it among the item types of a generated world.
    public TestManaPotion(Guid id, ItemCondition condition, ItemQuality quality) : base(id, condition, quality, CharacterResource.RedMana)
    {

    }

    public TestManaPotion(List<CharacterResource> manaTypes) : base(Guid.NewGuid(), new ItemCondition(0), new ItemQuality(0), manaTypes)
    {

    }
}
