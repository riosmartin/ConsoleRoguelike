using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.GameRules.Tests.Worlds;

public class WorldPropertiesTests
{
    private readonly CraftingRecipes _recipes = new CraftingRecipes(Array.Empty<Recipe>());
    private readonly CharacterAbilities _abilities = new CharacterAbilities(new Dictionary<Type, CharacterAbility>());
    private readonly ItemEnchantments _enchantments = new ItemEnchantments(new List<ItemEnchantment>());
    private readonly List<Type> _itemTypes = new List<Type> { typeof(BaseItem) };
    private readonly Dictionary<Type, HumanoidBlueprint> _blueprints = new Dictionary<Type, HumanoidBlueprint>();

    [Fact]
    public void Constructor_AssignsValues()
    {
        WorldProperties properties = new WorldProperties(_abilities, _enchantments, _itemTypes, _blueprints, _recipes);

        Assert.Same(_abilities, properties.CharacterAbilities);
        Assert.Same(_enchantments, properties.ItemEnchantments);
        Assert.Same(_itemTypes, properties.ItemTypes);
        Assert.Same(_blueprints, properties.HumanoidBlueprints);
        Assert.Same(_recipes, properties.CraftingRecipes);
    }

    [Fact]
    public void Constructor_NullArgument_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>("characterAbilities", () => new WorldProperties(null, _enchantments, _itemTypes, _blueprints, _recipes));
        Assert.Throws<ArgumentNullException>("itemEnchantments", () => new WorldProperties(_abilities, null, _itemTypes, _blueprints, _recipes));
        Assert.Throws<ArgumentNullException>("itemTypes", () => new WorldProperties(_abilities, _enchantments, null, _blueprints, _recipes));
        Assert.Throws<ArgumentNullException>("humanoidBlueprints", () => new WorldProperties(_abilities, _enchantments, _itemTypes, null, _recipes));
        Assert.Throws<ArgumentNullException>("craftingRecipes", () => new WorldProperties(_abilities, _enchantments, _itemTypes, _blueprints, null));
    }
}
