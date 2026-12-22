using ConsoleRoguelike.Demo.Items.Instances.Armor.Robe;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class ChannelingSkirtRecipe : BaseFabricArmorRecipe
{
    public ChannelingSkirtRecipe() : base(typeof(ChannelingSkirt), 2, CharacterSkill.Robes) { }
}
