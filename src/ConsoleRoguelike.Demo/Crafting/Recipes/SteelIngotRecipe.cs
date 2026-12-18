using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Ingots;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class SteelIngotRecipe : BaseRecipe
{
    public SteelIngotRecipe() : base(RecipeCategory.Ingots, typeof(SteelIngot), new CraftingRequirement[]
    {
        new IngredientRequirement(typeof(IronIngot), 2),
        new IngredientRequirement(typeof(Coal), 2),
        new SourceRequirement(CraftingSource.Anvil),
        new SourceRequirement(CraftingSource.Fire),
    }, isKnownFromStart: true)
    {
    }
}
