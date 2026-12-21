using ConsoleRoguelike.Demo.Items.Instances.Armor.Robe;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class ChannelingBootsRecipe : BaseFabricArmorRecipe
{
    public ChannelingBootsRecipe() : base(typeof(ChannelingBoots), 1, CharacterSkill.Robes) { }
}
