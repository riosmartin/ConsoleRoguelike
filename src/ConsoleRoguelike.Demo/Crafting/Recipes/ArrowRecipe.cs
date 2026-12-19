using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Ammunition;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Items;
namespace ConsoleRoguelike.Demo.Crafting.Recipes;
public class ArrowRecipe : BaseRecipe
{
    public ArrowRecipe() : base(RecipeCategory.Survival, typeof(Arrow),
        new CraftingRequirement[] { new IngredientRequirement(typeof(WoodLog), 1), new IngredientRequirement(typeof(BaseMetalIngot), 1) },
        isKnownFromStart: true, unlockedBy: new[] { new SkillRequirement(CharacterSkill.Survival, 0) }) { }
    public override List<Item> CreateProducts(Humanoid crafter, IReadOnlyList<Item> ingredients)
    {
        int condition = CraftingQuality.GetCondition(this, ingredients);
        int quality = CraftingQuality.GetQuality(crafter, this, ingredients);
        return Enumerable.Range(0, 10).Select(_ => (Item)new Arrow(Guid.NewGuid(), new ItemCondition(condition), new ItemQuality(quality))).ToList();
    }
}