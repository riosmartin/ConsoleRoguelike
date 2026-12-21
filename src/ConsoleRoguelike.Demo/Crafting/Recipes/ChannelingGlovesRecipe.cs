using ConsoleRoguelike.Demo.Items.Instances.Armor.Robe;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class ChannelingGlovesRecipe : BaseFabricArmorRecipe
{
    public ChannelingGlovesRecipe() : base(typeof(ChannelingGloves), 1, CharacterSkill.Robes) { }
}
