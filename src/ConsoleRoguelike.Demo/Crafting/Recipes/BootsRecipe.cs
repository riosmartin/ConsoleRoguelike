using ConsoleRoguelike.Demo.Items.Instances.Armor.Light;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class BootsRecipe : BaseFabricArmorRecipe
{
    public BootsRecipe() : base(typeof(Boots), 1, CharacterSkill.LightArmor) { }
}
