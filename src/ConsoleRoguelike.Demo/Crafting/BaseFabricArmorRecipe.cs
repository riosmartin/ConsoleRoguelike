using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Crafting;

public abstract class BaseFabricArmorRecipe : BaseRecipe
{
    public override bool CanLearnFromItem => false;

    protected BaseFabricArmorRecipe(Type product, int rolls, CharacterSkill armorSkill)
        : base(RecipeCategory.LightArmor, product, new CraftingRequirement[]
        {
            new IngredientRequirement(typeof(BaseFabricRoll), rolls, isSameType: true)
        }, unlockedBy: new[] { new SkillRequirement(CharacterSkill.Smithing, 20) }, qualitySkill: armorSkill) { }

    protected override Item CreateProduct(ItemCondition condition, ItemQuality quality, IReadOnlyList<Item> ingredients)
    {
        return (Item)Activator.CreateInstance(ProductType, Guid.NewGuid(), condition, quality, ingredients.OfType<BaseFabricRoll>().First().Fabric);
    }
}
