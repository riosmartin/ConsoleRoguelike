using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class LeatherRollRecipe : BaseRecipe
{
    public override bool CanLearnFromItem => false;

    public LeatherRollRecipe() : base(RecipeCategory.LightArmor, typeof(LeatherRoll), new CraftingRequirement[]
    {
        new IngredientRequirement(typeof(ClothRoll), 2),
    }, unlockedBy: new[] { new SkillRequirement(CharacterSkill.Smithing, 10) }) { }
}
