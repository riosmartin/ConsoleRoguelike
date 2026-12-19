using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class CookedFishRecipe : BaseRecipe
{
    public CookedFishRecipe() : base(RecipeCategory.Food, typeof(CookedFish), new CraftingRequirement[]
    {
        new IngredientRequirement(typeof(Fish), 1),
        new SourceRequirement(CraftingSource.Fire),
    }, isKnownFromStart: true, unlockedBy: new[] { new SkillRequirement(CharacterSkill.Cooking, 0) })
    {
    }
}
