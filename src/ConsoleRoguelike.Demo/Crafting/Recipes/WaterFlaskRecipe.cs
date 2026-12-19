using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class WaterFlaskRecipe : BaseRecipe
{
    public WaterFlaskRecipe() : base(RecipeCategory.Survival,
                                     typeof(WaterFlask),
                                     new CraftingRequirement[]
                                     {
                                         new IngredientRequirement(typeof(EmptyFlask), 1),
                                         new SourceRequirement(CraftingSource.Water, allowsCarried: false),
                                     },
                                     isKnownFromStart: true, unlockedBy: new[] { new SkillRequirement(CharacterSkill.Survival, 0) })
    {

    }
}
