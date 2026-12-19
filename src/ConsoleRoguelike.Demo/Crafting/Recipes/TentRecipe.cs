using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class TentRecipe : BaseRecipe
{
    public TentRecipe() : base(RecipeCategory.Survival, typeof(Tent), new CraftingRequirement[]
        { new IngredientRequirement(typeof(ClothRoll), 3), new IngredientRequirement(typeof(Rope), 2), new IngredientRequirement(typeof(WoodLog), 2) },
        unlockedBy: new[] { new SkillRequirement(CharacterSkill.Survival, 10) }) { }
}