using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.Demo.Items.Instances.Armor.Light;
using ConsoleRoguelike.Demo.Items.Jewelries;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Items.Enchantments;

public class ArchmageEnchantment : BaseItemEnchantment
{
    public ArchmageEnchantment() : base(2f)
    {
    }

    public override ItemRarity Rarity => ItemRarity.Epic;

    protected override void InternalApply(Item item)
    {
        Equipment equipment = (Equipment)item;
        equipment.AddCharacterMutator(new StatMutator(CharacterStat.RedSpellpower, 15));
        equipment.AddCharacterMutator(new StatMutator(CharacterStat.GreenSpellpower, 15));
        equipment.AddCharacterMutator(new StatMutator(CharacterStat.BlackSpellpower, 15));
        equipment.AddCharacterMutator(new StatMutator(CharacterStat.BlueSpellpower, 15));
    }

    public override bool CanBeAppliedTo(Item item)
    {
        return item is BaseLightArmor || 
               item is BaseHeavyArmor;
    }
}