using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Crafting;

/// <summary>
/// A sword forged at an anvil, of the metal of its ingots.
/// </summary>
public abstract class BaseSwordRecipe : BaseRecipe
{
    protected BaseSwordRecipe(Type swordType,
                              int ingots,
                              int requiredSkill) : base(RecipeCategory.Swords,
                                                        swordType,
                                                        new CraftingRequirement[]
                                                        {
                                                            new IngredientRequirement(typeof(BaseMetalIngot), ingots, isSameType: true),
                                                            new SourceRequirement(CraftingSource.Anvil),
                                                        },
                                                        unlockedBy: new[] { new SkillRequirement(CharacterSkill.Smithing, requiredSkill) },
                                                        qualitySkill: CharacterSkill.Swords)
    {

    }

    protected override Item CreateProduct(ItemCondition condition, ItemQuality quality, IReadOnlyList<Item> ingredients)
    {
        return (Item)Activator.CreateInstance(ProductType, Guid.NewGuid(), condition, quality, ingredients.OfType<BaseMetalIngot>().First().Metal);
    }
}
