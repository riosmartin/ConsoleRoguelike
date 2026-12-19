using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Items.Instances.Potions;
using ConsoleRoguelike.GameRules.Characters.Attributes;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Crafting;
namespace ConsoleRoguelike.Demo.Crafting.Recipes;
public class BluePotionRecipe : BaseRecipe
{
    public BluePotionRecipe() : base(RecipeCategory.Alchemy, typeof(BluePotion),
        new CraftingRequirement[] { new IngredientRequirement(typeof(BlueBerry), 3),
            new IngredientRequirement(typeof(EmptyFlask), 1, affectsQuality: false), new SourceRequirement(CraftingSource.Water) },
        unlockedBy: new[] { new SkillRequirement(CharacterSkill.Alchemy, 0) }, qualityAttribute: CharacterAttribute.Intelligence) { }
}