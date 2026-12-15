namespace ConsoleRoguelike.Demo.Tests.Fixtures;

// An item of each pool that only exists in the tests, created with the constructor every item of the game has, as a new one would.

public class TestPoolWeapon : BaseStaff
{
    public TestPoolWeapon(Guid id, ItemCondition condition, ItemQuality quality, Material material) : base(id, condition, quality, material, 1f, 10, 50, 5)
    {

    }
}

/// <summary>
/// The only kind of weapon that accepts a Rare enchantment, as it is also armor.
/// </summary>
public class TestPoolWeaponArmor : BaseStaff, Armor
{
    public TestPoolWeaponArmor(Guid id, ItemCondition condition, ItemQuality quality, Material material) : base(id, condition, quality, material, 1f, 10, 50, 5)
    {

    }

    public int GetResistance(Resistance resistance)
    {
        return 0;
    }
}

public class TestPoolArmor : BaseHeavyArmor
{
    public TestPoolArmor(Guid id, ItemCondition condition, ItemQuality quality, Material material) : base(id, condition, quality, 1f, 10, new[] { BodyPart.Head }, material, 1)
    {

    }
}

public class TestPoolPotion : BaseManaPotion
{
    public TestPoolPotion(Guid id, ItemCondition condition, ItemQuality quality) : base(id, condition, quality, CharacterResource.RedMana)
    {

    }
}

public class TestPoolBerry : BaseBerry
{
    public TestPoolBerry(Guid id, ItemCondition condition, ItemQuality quality) : base(id, condition, quality, CharacterResource.RedMana)
    {

    }
}

public class TestPoolWand : BaseMagicWand
{
    public TestPoolWand(Guid id, ItemCondition condition, ItemQuality quality) : base(id, condition, quality, 10, new SparkAbility())
    {

    }
}

public class TestPoolScroll : BaseScroll
{
    public TestPoolScroll(Guid id, ItemCondition condition, ItemQuality quality) : base(id, ItemCategory.ScrollBlank, condition, quality, 10)
    {

    }
}

public class TestPoolIngredient : BaseFoodIngredient
{
    public TestPoolIngredient(Guid id, ItemCondition condition, ItemQuality quality) : base(id, condition, quality, 1f, 10, 25, 1)
    {

    }
}

public class TestPoolBasicFood : BaseFoodBasic
{
    public TestPoolBasicFood(Guid id, ItemCondition condition, ItemQuality quality) : base(id, condition, quality, 1f, 20, 25, 2)
    {

    }
}

public class TestPoolDish : BaseDish
{
    public TestPoolDish(Guid id, ItemCondition condition, ItemQuality quality) : base(id, condition, quality, 1f, 60, 25, 40)
    {

    }
}

public class TestPoolDrink : BaseDrink
{
    public TestPoolDrink(Guid id, ItemCondition condition, ItemQuality quality) : base(id, condition, quality, 1f, 20, 25, 2)
    {

    }
}

public class TestPoolJewel : BaseJewelry
{
    public TestPoolJewel(Guid id, ItemCondition condition, ItemQuality quality, Material material) : base(id, condition, quality, 1f, 10, new[] { BodyPart.Neck }, material, ItemCategory.Necklace, 1)
    {

    }
}
