using ConsoleRoguelike.Demo.Items.Instances.Armor.Light;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class BreechesRecipe : BaseFabricArmorRecipe
{
    public BreechesRecipe() : base(typeof(Breeches), 2, CharacterSkill.LightArmor) { }
}
