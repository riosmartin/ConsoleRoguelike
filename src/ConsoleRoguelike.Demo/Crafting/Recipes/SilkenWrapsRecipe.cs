using ConsoleRoguelike.Demo.Items.Instances.Armor.Robe;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class SilkenWrapsRecipe : BaseFabricArmorRecipe
{
    public SilkenWrapsRecipe() : base(typeof(SilkenWraps), 1, CharacterSkill.Robes) { }
}
