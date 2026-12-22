using ConsoleRoguelike.Demo.Combat.OnHitEffects;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Combat.OnHitEffects;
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
        DealDamageOnHitEffect onHitEffect = new DealDamageOnHitEffect(DamageType.Magical, 7 * PowerMultiplier(item));

        if (item is MeleeWeapon meleeWeapon)
            meleeWeapon.AddOnHitEffect(onHitEffect);
        else if (item is RangedWeapon rangedWeapon)
            rangedWeapon.AddOnHitEffect(onHitEffect, new EventBag());
    }

    public override void UpgradeLegacyEffects(Item item)
    {
        List<OnHitEffect> effects = item is MeleeWeapon melee ? melee.OnHitEffects : ((RangedWeapon)item).OnHitEffects;
        var oldEffect = effects.OfType<DealDamageOnHitEffect>().LastOrDefault(x => x.DamageType == DamageType.Magical && x.Damage == 7);
        if (oldEffect != null)
        {
            effects.Remove(oldEffect);
            effects.Add(new DealDamageOnHitEffect(DamageType.Magical, 7 * PowerMultiplier(item)));
        }
    }

    public override bool CanBeAppliedTo(Item item)
    {
        return item is MeleeWeapon || item is RangedWeapon;
    }
}