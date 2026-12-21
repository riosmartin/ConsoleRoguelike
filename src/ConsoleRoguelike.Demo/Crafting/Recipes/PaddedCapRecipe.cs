using ConsoleRoguelike.Demo.Items.Instances.Armor.Light;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class PaddedCapRecipe : BaseFabricArmorRecipe
{
    public PaddedCapRecipe() : base(typeof(PaddedCap), 1, CharacterSkill.LightArmor) { }
}
