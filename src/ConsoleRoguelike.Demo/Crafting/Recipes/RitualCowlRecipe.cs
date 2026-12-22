using ConsoleRoguelike.Demo.Items.Instances.Armor.Robe;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class RitualCowlRecipe : BaseFabricArmorRecipe
{
    public RitualCowlRecipe() : base(typeof(RitualCowl), 1, CharacterSkill.Robes) { }
}
