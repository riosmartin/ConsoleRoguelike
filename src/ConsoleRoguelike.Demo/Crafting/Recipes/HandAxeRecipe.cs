using ConsoleRoguelike.Demo.Items.Instances.Weapons.Axes;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Items;
namespace ConsoleRoguelike.Demo.Crafting.Recipes;
public class HandAxeRecipe : BaseRecipe
{
    public HandAxeRecipe() : base(RecipeCategory.Axes, typeof(HandAxe),
        new CraftingRequirement[] { new IngredientRequirement(typeof(BaseMetalIngot), 2, isSameType: true), new SourceRequirement(CraftingSource.Anvil) },
        isKnownFromStart: true, unlockedBy: new[] { new SkillRequirement(CharacterSkill.Smithing, 0) }, qualitySkill: CharacterSkill.Axes) { }

    protected override Item CreateProduct(ItemCondition condition, ItemQuality quality, IReadOnlyList<Item> ingredients)
        => new HandAxe(Guid.NewGuid(), condition, quality, ingredients.OfType<BaseMetalIngot>().First().Metal);
}