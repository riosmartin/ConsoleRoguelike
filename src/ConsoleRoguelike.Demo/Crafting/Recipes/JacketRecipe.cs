using ConsoleRoguelike.Demo.Items.Instances.Armor.Light;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class JacketRecipe : BaseFabricArmorRecipe
{
    public JacketRecipe() : base(typeof(Jacket), 3, CharacterSkill.LightArmor) { }
}
