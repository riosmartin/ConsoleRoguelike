using ConsoleRoguelike.Demo.Items.Instances.Armor.Light;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class HoodRecipe : BaseFabricArmorRecipe
{
    public HoodRecipe() : base(typeof(Hood), 1, CharacterSkill.LightArmor) { }
}
