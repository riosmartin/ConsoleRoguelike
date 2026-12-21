using ConsoleRoguelike.Demo.Items.Instances.Armor.Robe;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class RitualGlovesRecipe : BaseFabricArmorRecipe
{
    public RitualGlovesRecipe() : base(typeof(RitualGloves), 1, CharacterSkill.Robes) { }
}
