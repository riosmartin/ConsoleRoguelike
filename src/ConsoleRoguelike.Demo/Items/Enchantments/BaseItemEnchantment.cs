using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Items.Enchantments;

namespace ConsoleRoguelike.Demo.Items.Enchantments;

public abstract class BaseItemEnchantment : ItemEnchantment
{
    public float ValueModifier { get; }
    public abstract ItemRarity Rarity { get; }

    protected BaseItemEnchantment(float valueModifier)
    {
        ValueModifier = valueModifier;
    }

    public void Apply(Item item)
    {
        item.AlterBaseValue((int)(item.BaseValue * (1f - ValueModifier)));
        InternalApply(item);
    }

    protected abstract void InternalApply(Item item);

    public abstract bool CanBeAppliedTo(Item item);
    
}