using ConsoleRoguelike.Demo.Items.Instances.Armor.Robe;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class RitualLegwrapsRecipe : BaseFabricArmorRecipe
{
    public RitualLegwrapsRecipe() : base(typeof(RitualLegwraps), 2, CharacterSkill.Robes) { }
}
