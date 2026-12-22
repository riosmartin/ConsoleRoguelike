using ConsoleRoguelike.Demo.Items.Instances.Armor.Robe;
using ConsoleRoguelike.GameRules.Characters.Skills;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class RitualShoesRecipe : BaseFabricArmorRecipe
{
    public RitualShoesRecipe() : base(typeof(RitualShoes), 1, CharacterSkill.Robes) { }
}
