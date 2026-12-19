using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class CampfireKitRecipe : BaseRecipe
{
    public CampfireKitRecipe() : base(RecipeCategory.Survival,
                                      typeof(CampfireKit),
                                      new CraftingRequirement[]
                                      {
                                          new IngredientRequirement(typeof(WoodLog), 2),
                                      },
                                      isKnownFromStart: true, unlockedBy: new[] { new SkillRequirement(CharacterSkill.Survival, 0) })
    {

    }
}
