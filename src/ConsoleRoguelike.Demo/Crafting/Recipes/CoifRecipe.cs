using ConsoleRoguelike.Demo.Items.Instances.Armor.Light;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class CoifRecipe : BaseFabricArmorRecipe
{
    public CoifRecipe() : base(typeof(Coif), 1, CharacterSkill.LightArmor) { }
}
