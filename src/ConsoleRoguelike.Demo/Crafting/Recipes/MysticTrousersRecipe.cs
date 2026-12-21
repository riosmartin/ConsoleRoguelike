using ConsoleRoguelike.Demo.Items.Instances.Armor.Robe;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class MysticTrousersRecipe : BaseFabricArmorRecipe
{
    public MysticTrousersRecipe() : base(typeof(MysticTrousers), 2, CharacterSkill.Robes) { }
}
