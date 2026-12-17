using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class TorchRecipe : BaseRecipe
{
    public TorchRecipe() : base(RecipeCategory.Survival,
                                typeof(Torch),
                                new CraftingRequirement[]
                                {
                                    new IngredientRequirement(typeof(WoodLog), 2),
                                    new SourceRequirement(CraftingSource.Fire),
                                },
                                isKnownFromStart: true)
    {

    }
}
