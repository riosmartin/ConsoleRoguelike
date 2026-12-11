namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

/// <summary>
/// Configurable <see cref="ItemEnchantment"/> that records the items it was applied to.
/// </summary>
public class TestItemEnchantment : ItemEnchantment
{
    private readonly Func<Item, bool> _canBeAppliedTo;

    public float ValueModifier { get; }
    public ItemRarity Rarity { get; }
    public List<Item> AppliedTo { get; } = new List<Item>();

    public TestItemEnchantment(ItemRarity rarity, Func<Item, bool> canBeAppliedTo = null, float valueModifier = 1f)
    {
        Rarity = rarity;
        ValueModifier = valueModifier;
        _canBeAppliedTo = canBeAppliedTo ?? (_ => true);
    }

    public void Apply(Item item)
    {
        AppliedTo.Add(item);
    }

    public bool CanBeAppliedTo(Item item)
    {
        return _canBeAppliedTo(item);
    }
}
