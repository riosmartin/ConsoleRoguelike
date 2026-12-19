using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Items;
namespace ConsoleRoguelike.Demo.Crafting.Recipes;
public class PickaxeRecipe : BaseRecipe
{
    public PickaxeRecipe() : base(RecipeCategory.Ingots, typeof(Pickaxe),
        new CraftingRequirement[] { new IngredientRequirement(typeof(BaseMetalIngot), 2, isSameType: true), new SourceRequirement(CraftingSource.Anvil) },
        isKnownFromStart: true, unlockedBy: new[] { new SkillRequirement(CharacterSkill.Smithing, 0) }, qualitySkill: null) { }

    protected override Item CreateProduct(ItemCondition condition, ItemQuality quality, IReadOnlyList<Item> ingredients)
        => new Pickaxe(Guid.NewGuid(), condition, quality, ingredients.OfType<BaseMetalIngot>().First().Metal);
}