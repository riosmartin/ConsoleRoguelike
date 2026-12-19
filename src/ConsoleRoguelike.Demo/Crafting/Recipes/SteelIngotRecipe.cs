using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Ingots;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class SteelIngotRecipe : BaseRecipe
{
    public override bool CanLearnFromItem => false;

    public SteelIngotRecipe() : base(RecipeCategory.Ingots, typeof(SteelIngot), new CraftingRequirement[]
    {
        new IngredientRequirement(typeof(IronIngot), 2),
        new IngredientRequirement(typeof(Coal), 2),
        new SourceRequirement(CraftingSource.Anvil),
        new SourceRequirement(CraftingSource.Fire),
    }, unlockedBy: new[] { new SkillRequirement(CharacterSkill.Smithing, 25) })
    {
    }
}
