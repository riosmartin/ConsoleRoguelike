using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Enchantments;

public class WardingEnchantment : BaseItemEnchantment
{
    public WardingEnchantment() : base(1.33f)
    {
    }

    public override ItemRarity Rarity => ItemRarity.Rare;

    protected override void InternalApply(Item item)
    {
        Equipment equipment = (Equipment)item;
        equipment.AddCharacterMutator(new StatMutator(CharacterStat.MagicalResistance, 10 * PowerMultiplier(item)));
        equipment.AddCharacterMutator(new StatMutator(CharacterStat.PhantasmalResistance, 10 * PowerMultiplier(item)));

    }

    public override void UpgradeLegacyEffects(Item item)
    {
        UpgradeStat(item, CharacterStat.MagicalResistance, 10);
        UpgradeStat(item, CharacterStat.PhantasmalResistance, 10);
    }

    public override bool CanBeAppliedTo(Item item)
    {
        return item is Armor;
    }
}