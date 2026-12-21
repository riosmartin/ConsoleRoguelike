using ConsoleRoguelike.Demo.Items.Instances.Armor.Light;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class FingerlessGlovesRecipe : BaseFabricArmorRecipe
{
    public FingerlessGlovesRecipe() : base(typeof(FingerlessGloves), 1, CharacterSkill.LightArmor) { }
}
