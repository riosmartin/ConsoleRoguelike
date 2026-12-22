using ConsoleRoguelike.Demo.Items.Instances.Armor.Light;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class GlovesRecipe : BaseFabricArmorRecipe
{
    public GlovesRecipe() : base(typeof(Gloves), 1, CharacterSkill.LightArmor) { }
}
