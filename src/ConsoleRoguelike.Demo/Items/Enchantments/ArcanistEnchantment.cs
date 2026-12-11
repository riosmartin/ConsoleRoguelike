using ConsoleRoguelike.Demo.Combat.OnHitEffects;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Items.Mutators;

namespace ConsoleRoguelike.Demo.Items.Enchantments;

public class ArcanistEnchantment : BaseItemEnchantment
{
    public ArcanistEnchantment() : base(1.25f)
    {

    }

    public override ItemRarity Rarity => ItemRarity.Uncommon;

    protected override void InternalApply(Item item)
    {
        DealDamageOnHitEffect onHitEffect = new DealDamageOnHitEffect(DamageType.Magical, 7);

        if (item is MeleeWeapon meleeWeapon)
            meleeWeapon.AddOnHitEffect(onHitEffect);
        else if (item is RangedWeapon rangedWeapon)
            rangedWeapon.AddOnHitEffect(onHitEffect, new EventBag());
    }

    public override bool CanBeAppliedTo(Item item)
    {
        return item is MeleeWeapon || item is RangedWeapon;
    }
}