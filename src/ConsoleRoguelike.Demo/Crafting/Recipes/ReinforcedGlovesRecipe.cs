using ConsoleRoguelike.Demo.Items.Instances.Armor.Light;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class ReinforcedGlovesRecipe : BaseFabricArmorRecipe
{
    public ReinforcedGlovesRecipe() : base(typeof(ReinforcedGloves), 1, CharacterSkill.LightArmor) { }
}
