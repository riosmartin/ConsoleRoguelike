using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Items.Enchantments;

namespace ConsoleRoguelike.Demo.Items.Enchantments;

public abstract class BaseItemEnchantment : ItemEnchantment
{
    private readonly float _baseValueModifier;
    public abstract ItemRarity Rarity { get; }

    protected BaseItemEnchantment(float baseValueModifier)
    {
        _baseValueModifier = baseValueModifier;
    }

    public void Apply(Item item)
    {
        item.AlterBaseValue((int)(item.BaseValue * _baseValueModifier));
        InternalApply(item);
    }

    protected abstract void InternalApply(Item item);

    public abstract bool CanBeAppliedTo(Item item);
    
}