using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Ingots;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class IronIngotRecipe : BaseRecipe
{
    public IronIngotRecipe() : base(RecipeCategory.Ingots, typeof(IronIngot), new CraftingRequirement[]
    {
        new IngredientRequirement(typeof(IronOre), 2),
        new SourceRequirement(CraftingSource.Anvil),
        new SourceRequirement(CraftingSource.Fire),
    }, isKnownFromStart: true, unlockedBy: new[] { new SkillRequirement(CharacterSkill.Smithing, 0) })
    {
    }
}
