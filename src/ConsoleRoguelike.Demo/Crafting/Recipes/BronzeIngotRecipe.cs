using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Ingots;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class BronzeIngotRecipe : BaseRecipe
{
    public BronzeIngotRecipe() : base(RecipeCategory.Ingots, typeof(BronzeIngot), new CraftingRequirement[]
    {
        new IngredientRequirement(typeof(CopperOre), 1),
        new IngredientRequirement(typeof(TinOre), 1),
        new SourceRequirement(CraftingSource.Anvil),
        new SourceRequirement(CraftingSource.Fire),
    }, isKnownFromStart: true, unlockedBy: new[] { new SkillRequirement(CharacterSkill.Smithing, 0) })
    {
    }
}
