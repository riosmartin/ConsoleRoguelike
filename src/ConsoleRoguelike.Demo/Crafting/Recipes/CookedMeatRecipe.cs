using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class CookedMeatRecipe : BaseRecipe
{
    public CookedMeatRecipe() : base(RecipeCategory.Food,
                                     typeof(CookedMeat),
                                     new CraftingRequirement[]
                                     {
                                         new IngredientRequirement(typeof(RawMeat), 1),
                                         new SourceRequirement(CraftingSource.Fire),
                                     },
                                     isKnownFromStart: true, unlockedBy: new[] { new SkillRequirement(CharacterSkill.Cooking, 0) })
    {

    }
}
