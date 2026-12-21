using ConsoleRoguelike.Demo.Items.Instances.Armor.Light;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class PaddedLeggingsRecipe : BaseFabricArmorRecipe
{
    public PaddedLeggingsRecipe() : base(typeof(PaddedLeggings), 2, CharacterSkill.LightArmor) { }
}
