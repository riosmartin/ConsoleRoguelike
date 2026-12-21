using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class HardleatherRollRecipe : BaseRecipe
{
    public override bool CanLearnFromItem => false;

    public HardleatherRollRecipe() : base(RecipeCategory.LightArmor, typeof(HardleatherRoll), new CraftingRequirement[]
    {
        new IngredientRequirement(typeof(LeatherRoll), 2),
    }, unlockedBy: new[] { new SkillRequirement(CharacterSkill.Smithing, 25) }) { }
}
