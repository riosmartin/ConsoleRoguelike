using ConsoleRoguelike.Demo.Items.Instances.Armor.Robe;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class MysticHoodRecipe : BaseFabricArmorRecipe
{
    public MysticHoodRecipe() : base(typeof(MysticHood), 1, CharacterSkill.Robes) { }
}
