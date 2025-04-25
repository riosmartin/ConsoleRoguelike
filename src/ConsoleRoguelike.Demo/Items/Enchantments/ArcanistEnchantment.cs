using ConsoleRoguelike.Demo.Combat.OnHitEffects;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Items.Enchantments;

namespace ConsoleRoguelike.Demo.Items.Enchantments;

public class ArcanistEnchantment : ItemEnchantment
{
    public ItemRarity Rarity => ItemRarity.Uncommon;

    public void Apply(Item item)
    {
        MeleeWeapon meleeWeapon = (MeleeWeapon)item;
        meleeWeapon.AddOnHitEffect(new DealDamageOnHitEffect(DamageType.Magical, 7));
    }

    public bool CanBeAppliedTo(Item item)
    {
        return item is MeleeWeapon || item is RangedWeapon;
    }
}