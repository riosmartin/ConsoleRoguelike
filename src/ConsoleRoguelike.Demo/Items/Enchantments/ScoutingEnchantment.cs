using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Enchantments;

public class ScoutingEnchantment : BaseItemEnchantment
{
    public ScoutingEnchantment() : base(1.25f)
    {

    }

    public override ItemRarity Rarity => ItemRarity.Uncommon;

    protected override void InternalApply(Item item)
    {
        Equipment equipment = (Equipment)item;
        equipment.AddCharacterMutator(new StatMutator(CharacterStat.VisionRange, PowerMultiplier(item)));
    }

    public override void UpgradeLegacyEffects(Item item)
    {
        UpgradeStat(item, CharacterStat.VisionRange, 1);
    }

    public override bool CanBeAppliedTo(Item item)
    {
        return item is Equipment;
    }
}
