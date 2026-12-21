using ConsoleRoguelike.Demo.Items.Instances.Armor.Light;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class VestRecipe : BaseFabricArmorRecipe
{
    public VestRecipe() : base(typeof(Vest), 3, CharacterSkill.LightArmor) { }
}
