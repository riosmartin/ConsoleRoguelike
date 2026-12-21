using ConsoleRoguelike.Demo.Items.Instances.Armor.Light;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class ReinforcedBootsRecipe : BaseFabricArmorRecipe
{
    public ReinforcedBootsRecipe() : base(typeof(ReinforcedBoots), 1, CharacterSkill.LightArmor) { }
}
