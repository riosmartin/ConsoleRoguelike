using ConsoleRoguelike.Demo.Items.Instances.Armor.Robe;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class WardweaversRobeRecipe : BaseFabricArmorRecipe
{
    public WardweaversRobeRecipe() : base(typeof(WardweaversRobe), 3, CharacterSkill.Robes) { }
}
