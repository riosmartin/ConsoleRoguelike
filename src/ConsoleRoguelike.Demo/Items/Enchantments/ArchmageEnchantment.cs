using ConsoleRoguelike.Demo.Items.Armors;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Characters.Mutators;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Items.Enchantments;

namespace ConsoleRoguelike.Demo.Items.Enchantments;

public class ArchmageEnchantment : ItemEnchantment
{
    public ItemRarity Rarity => ItemRarity.Epic;

    public void Apply(Item item)
    {
        Equipment equipment = (Equipment)item;
        equipment.AddMutator(new StatMutator(CharacterStat.RedSpellpower, 15));
        equipment.AddMutator(new StatMutator(CharacterStat.GreenSpellpower, 15));
        equipment.AddMutator(new StatMutator(CharacterStat.BlackSpellpower, 15));
        equipment.AddMutator(new StatMutator(CharacterStat.BlueSpellpower, 15));
    }

    public bool CanBeAppliedTo(Item item)
    {
        return item is BaseGloves || 
               item is BaseChestPiece;
    }
}