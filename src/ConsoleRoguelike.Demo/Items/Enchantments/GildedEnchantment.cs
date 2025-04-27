using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Enchantments;

public class GildedEnchantment : BaseItemEnchantment
{
    public GildedEnchantment() : base(0.75f)
    {

    }

    public override ItemRarity Rarity => ItemRarity.Uncommon;

    protected override void InternalApply(Item item)
    {

    }

    public override bool CanBeAppliedTo(Item item)
    {
        return item is Equipment;
    }
}