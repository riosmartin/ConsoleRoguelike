using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Items.Instances.Potions;
using ConsoleRoguelike.GameRules.Characters.Attributes;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Crafting;
namespace ConsoleRoguelike.Demo.Crafting.Recipes;
public class RedPotionRecipe : BaseRecipe
{
    public RedPotionRecipe() : base(RecipeCategory.Alchemy, typeof(RedPotion),
        new CraftingRequirement[] { new IngredientRequirement(typeof(RedBerry), 3),
            new IngredientRequirement(typeof(EmptyFlask), 1, affectsQuality: false), new SourceRequirement(CraftingSource.Water) },
        isKnownFromStart: true, unlockedBy: new[] { new SkillRequirement(CharacterSkill.Alchemy, 0) }, qualityAttribute: CharacterAttribute.Intelligence) { }
}