using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Crafting;
namespace ConsoleRoguelike.Demo.Crafting.Recipes;
public class RopeRecipe : BaseRecipe
{
    public RopeRecipe() : base(RecipeCategory.Survival, typeof(Rope),
        new CraftingRequirement[] { new IngredientRequirement(typeof(ClothRoll), 1) },
        isKnownFromStart: true, unlockedBy: new[] { new SkillRequirement(CharacterSkill.Survival, 0) }) { }
}