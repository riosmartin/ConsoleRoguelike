using ConsoleRoguelike.Demo.Items.Instances.Weapons.Daggers;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Items;
namespace ConsoleRoguelike.Demo.Crafting.Recipes;
public class PugioRecipe : BaseRecipe
{
    public PugioRecipe() : base(RecipeCategory.Daggers, typeof(Pugio),
        new CraftingRequirement[] { new IngredientRequirement(typeof(BaseMetalIngot), 1, isSameType: true), new SourceRequirement(CraftingSource.Anvil) },
        isKnownFromStart: true, unlockedBy: new[] { new SkillRequirement(CharacterSkill.Smithing, 0) }, qualitySkill: CharacterSkill.Daggers) { }

    protected override Item CreateProduct(ItemCondition condition, ItemQuality quality, IReadOnlyList<Item> ingredients)
        => new Pugio(Guid.NewGuid(), condition, quality, ingredients.OfType<BaseMetalIngot>().First().Metal);
}