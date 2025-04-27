using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Items.Enchantments;
using ConsoleRoguelike.GameRules.Items.Mutators;

namespace ConsoleRoguelike.Demo.Items.Enchantments;

public class WardingEnchantment : BaseItemEnchantment
{
    public WardingEnchantment() : base(0.33f)
    {
    }

    public override ItemRarity Rarity => ItemRarity.Rare;

    protected override void InternalApply(Item item)
    {
        Equipment equipment = (Equipment)item;
        equipment.AddCharacterMutator(new StatMutator(CharacterStat.MagicalResistance, 10));
        equipment.AddCharacterMutator(new StatMutator(CharacterStat.PhantasmalResistance, 10));

    }

    public override bool CanBeAppliedTo(Item item)
    {
        return item is BaseGloves || 
               item is BaseChestPiece;
    }
}