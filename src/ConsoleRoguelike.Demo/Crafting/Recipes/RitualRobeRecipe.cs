using ConsoleRoguelike.Demo.Items.Instances.Armor.Robe;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class RitualRobeRecipe : BaseFabricArmorRecipe
{
    public RitualRobeRecipe() : base(typeof(RitualRobe), 3, CharacterSkill.Robes) { }
}
