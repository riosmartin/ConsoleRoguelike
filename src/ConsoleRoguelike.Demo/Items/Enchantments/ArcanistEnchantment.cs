using ConsoleRoguelike.Demo.Combat.OnHitEffects;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Items.Mutators;

namespace ConsoleRoguelike.Demo.Items.Enchantments;

public class ArcanistEnchantment : BaseItemEnchantment
{
    public ArcanistEnchantment() : base(0.25f)
    {

    }

    public override ItemRarity Rarity => ItemRarity.Uncommon;

    protected override void InternalApply(Item item)
    {
        MeleeWeapon meleeWeapon = (MeleeWeapon)item;
        meleeWeapon.AddOnHitEffect(new DealDamageOnHitEffect(DamageType.Magical, 7));
        item.AddMutator(new ValueMutator((int)(item.BaseValue * 0.25f)));
    }

    public override bool CanBeAppliedTo(Item item)
    {
        return item is MeleeWeapon || item is RangedWeapon;
    }
}