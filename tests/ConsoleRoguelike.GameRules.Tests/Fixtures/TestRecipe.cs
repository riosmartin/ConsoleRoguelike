using ConsoleRoguelike.GameRules.Characters.Attributes;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.GameRules.Tests.Fixtures;

/// <summary>
/// A recipe with what the test gives it. It makes one <see cref="TestProduct"/> with the crafting quality and condition.
/// </summary>
public class TestRecipe : Recipe
{
    public RecipeCategory Category { get; init; } = RecipeCategory.Food;
    public bool IsKnownFromStart { get; init; }
    public IReadOnlyList<SkillRequirement> UnlockedBy { get; init; } = Array.Empty<SkillRequirement>();
    public IReadOnlyList<CraftingRequirement> Requirements { get; init; } = Array.Empty<CraftingRequirement>();
    public Dictionary<CharacterResource, int> Costs { get; init; } = new Dictionary<CharacterResource, int>();
    public CharacterSkill? QualitySkill { get; init; }
    public CharacterAttribute QualityAttribute { get; init; } = CharacterAttribute.Dexterity;
    public Type ProductType => typeof(TestProduct);

    public List<Item> CreateProducts(Humanoid crafter, IReadOnlyList<Item> ingredients)
    {
        return new List<Item>
        {
            new TestProduct(Guid.NewGuid(),
                            new ItemCondition(CraftingQuality.GetCondition(this, ingredients)),
                            new ItemQuality(CraftingQuality.GetQuality(crafter, this, ingredients))),
        };
    }
}
