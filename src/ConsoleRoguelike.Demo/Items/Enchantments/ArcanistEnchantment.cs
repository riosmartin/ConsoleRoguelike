using ConsoleRoguelike.Demo.Combat.OnHitEffects;
using ConsoleRoguelike.GameRules.Combat;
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
        MeleeWeapon meleeWeapon = (MeleeWeapon)item;
        meleeWeapon.AddOnHitEffect(new DealDamageOnHitEffect(DamageType.Magical, 7));
    }

    public override bool CanBeAppliedTo(Item item)
    {
        return item is MeleeWeapon || item is RangedWeapon;
    }
}