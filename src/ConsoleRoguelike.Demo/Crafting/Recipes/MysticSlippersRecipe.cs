using ConsoleRoguelike.Demo.Items.Instances.Armor.Robe;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class MysticSlippersRecipe : BaseFabricArmorRecipe
{
    public MysticSlippersRecipe() : base(typeof(MysticSlippers), 1, CharacterSkill.Robes) { }
}
