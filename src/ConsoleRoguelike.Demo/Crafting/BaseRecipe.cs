using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Attributes;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Items;

namespace ConsoleRoguelike.Demo.Crafting;

/// <summary>
/// A recipe that makes one item of a type, with the quality and condition of its ingredients.
/// </summary>
public abstract class BaseRecipe : Recipe
{
    public RecipeCategory Category { get; }
    public bool IsKnownFromStart { get; }
    public virtual bool CanLearnFromItem => true;
    public IReadOnlyList<SkillRequirement> UnlockedBy { get; }
    public IReadOnlyList<CraftingRequirement> Requirements { get; }
    public Dictionary<CharacterResource, int> Costs { get; }
    public CharacterSkill? QualitySkill { get; }
    public CharacterAttribute QualityAttribute { get; }
    public Type ProductType { get; }

    protected BaseRecipe(RecipeCategory category,
                         Type productType,
                         CraftingRequirement[] requirements,
                         bool isKnownFromStart = false,
                         SkillRequirement[] unlockedBy = null,
                         Dictionary<CharacterResource, int> costs = null,
                         CharacterSkill? qualitySkill = null,
                         CharacterAttribute qualityAttribute = CharacterAttribute.Dexterity)
    {
        Category = category;
        ProductType = productType ?? throw new ArgumentNullException(nameof(productType));
        Requirements = requirements ?? throw new ArgumentNullException(nameof(requirements));
        IsKnownFromStart = isKnownFromStart;
        UnlockedBy = unlockedBy ?? Array.Empty<SkillRequirement>();
        Costs = costs ?? new Dictionary<CharacterResource, int>();
        QualitySkill = qualitySkill;
        QualityAttribute = qualityAttribute;
    }

    public virtual List<Item> CreateProducts(Humanoid crafter, IReadOnlyList<Item> ingredients)
    {
        ItemCondition condition = new ItemCondition(GetCondition(ingredients));
        ItemQuality quality = new ItemQuality(CraftingQuality.GetQuality(crafter, this, ingredients));

        return new List<Item> { CreateProduct(condition, quality, ingredients) };
    }

    protected virtual int GetCondition(IReadOnlyList<Item> ingredients)
    {
        return CraftingQuality.GetCondition(this, ingredients);
    }

    protected virtual Item CreateProduct(ItemCondition condition, ItemQuality quality, IReadOnlyList<Item> ingredients)
    {
        return (Item)Activator.CreateInstance(ProductType, Guid.NewGuid(), condition, quality);
    }
}
