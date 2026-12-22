using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class MagicLeatherRollRecipe : BaseRecipe
{
    public override bool CanLearnFromItem => false;

    public MagicLeatherRollRecipe() : base(RecipeCategory.LightArmor, typeof(MagicLeatherRoll), new CraftingRequirement[]
    {
        new IngredientRequirement(typeof(ElegantLeatherRoll), 2),
    }, unlockedBy: new[] { new SkillRequirement(CharacterSkill.Smithing, 75) }) { }
}
