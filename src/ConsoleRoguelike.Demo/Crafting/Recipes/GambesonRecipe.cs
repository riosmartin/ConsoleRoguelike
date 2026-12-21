using ConsoleRoguelike.Demo.Items.Instances.Armor.Light;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class GambesonRecipe : BaseFabricArmorRecipe
{
    public GambesonRecipe() : base(typeof(Gambeson), 3, CharacterSkill.LightArmor) { }
}
