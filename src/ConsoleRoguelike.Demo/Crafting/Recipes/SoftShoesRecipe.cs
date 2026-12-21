using ConsoleRoguelike.Demo.Items.Instances.Armor.Light;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class SoftShoesRecipe : BaseFabricArmorRecipe
{
    public SoftShoesRecipe() : base(typeof(SoftShoes), 1, CharacterSkill.LightArmor) { }
}
