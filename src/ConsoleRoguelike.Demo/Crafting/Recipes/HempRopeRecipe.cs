using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class HempRopeRecipe : BaseRecipe
{
    public HempRopeRecipe() : base(RecipeCategory.Survival, typeof(Rope),
        new CraftingRequirement[] { new IngredientRequirement(typeof(Hemp), 2) },
        isKnownFromStart: true, unlockedBy: new[] { new SkillRequirement(CharacterSkill.Survival, 0) }) { }
}