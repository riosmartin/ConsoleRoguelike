using ConsoleRoguelike.Demo.Items.Instances.Armor.Robe;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class ChannelersRobeRecipe : BaseFabricArmorRecipe
{
    public ChannelersRobeRecipe() : base(typeof(ChannelersRobe), 3, CharacterSkill.Robes) { }
}
