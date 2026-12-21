using ConsoleRoguelike.Demo.Items.Instances.Armor.Light;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class PantsRecipe : BaseFabricArmorRecipe
{
    public PantsRecipe() : base(typeof(Pants), 2, CharacterSkill.LightArmor) { }
}
