using ConsoleRoguelike.Demo.Items.Instances.Armor.Robe;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class RitualHeadbandRecipe : BaseFabricArmorRecipe
{
    public RitualHeadbandRecipe() : base(typeof(RitualHeadband), 1, CharacterSkill.Robes) { }
}
