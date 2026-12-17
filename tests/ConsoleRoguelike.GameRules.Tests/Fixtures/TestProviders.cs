using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

/// <summary>
/// An item that gives a source, counting how many times it was used.
/// </summary>
public class TestProviderItem : BaseItem, CraftingSourceProvider
{
    private readonly CraftingSource _source;
    public bool IsSpentByUse { get; }
    public Dictionary<CharacterResource, int> CraftingCosts { get; } = new Dictionary<CharacterResource, int>();
    public int Uses { get; private set; }

    public TestProviderItem(CraftingSource source, bool isSpentByUse = false, int value = 10)
        : base(Guid.NewGuid(), ItemCategory.Tool, new ItemCondition(0), new ItemQuality(0), 1f, value)
    {
        _source = source;
        IsSpentByUse = isSpentByUse;
    }

    public bool Provides(CraftingSource source)
    {
        return source == _source;
    }

    public void OnUsedForCrafting(Humanoid user, World world, EventBag eventBag)
    {
        Uses++;
    }
}

/// <summary>
/// An item that is an ingredient and gives fire.
/// </summary>
public class TestProviderIngredient : TestProviderItem, TestGroup
{
    public TestProviderIngredient() : base(CraftingSource.Fire)
    {

    }
}

/// <summary>
/// An ability that gives fire for 2 red mana, with Red Magic 1.
/// </summary>
public class TestProviderAbility : CharacterAbility, CraftingSourceProvider
{
    public CharacterSkill ParentSkill => CharacterSkill.RedMagic;
    public int MinimumSkillRequired => 1;
    public bool IsSpentByUse => true;
    public Dictionary<CharacterResource, int> CraftingCosts { get; } = new Dictionary<CharacterResource, int> { { CharacterResource.RedMana, 2 } };

    public bool Provides(CraftingSource source)
    {
        return source is CraftingSource.Fire;
    }

    public void OnUsedForCrafting(Humanoid user, World world, EventBag eventBag)
    {

    }
}

/// <summary>
/// An inhabitant that gives fire and expires.
/// </summary>
public class TestExpiringInhabitant : ExpiringInhabitant, CraftingSourceProvider
{
    public Guid Id { get; } = Guid.NewGuid();
    public int ExpiresAtRound { get; }
    public bool BlocksVision => false;
    public bool AllowsItemBeneath => true;
    public bool IsSpentByUse => false;
    public Dictionary<CharacterResource, int> CraftingCosts { get; } = new Dictionary<CharacterResource, int>();

    public TestExpiringInhabitant(int expiresAtRound = 300)
    {
        ExpiresAtRound = expiresAtRound;
    }

    public bool Provides(CraftingSource source)
    {
        return source is CraftingSource.Fire;
    }

    public void OnUsedForCrafting(Humanoid user, World world, EventBag eventBag)
    {

    }

    public bool CanBeAttacked()
    {
        return false;
    }

    public AttackResult ReceiveAttack(Attack attack, World world, EventBag eventBag)
    {
        return AttackResult.Ignored;
    }

    public int GetResistance(Resistance resistance)
    {
        return 0;
    }
}
