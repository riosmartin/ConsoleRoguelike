using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Demo.Crafting.Recipes;

public class ElegantLeatherRollRecipe : BaseRecipe
{
    public override bool CanLearnFromItem => false;

    public ElegantLeatherRollRecipe() : base(RecipeCategory.LightArmor, typeof(ElegantLeatherRoll), new CraftingRequirement[]
    {
        new IngredientRequirement(typeof(HardleatherRoll), 2),
    }, unlockedBy: new[] { new SkillRequirement(CharacterSkill.Smithing, 50) }) { }
}
