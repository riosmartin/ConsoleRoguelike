using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.GameRules.Tests.Crafting;

public class CraftingQualityTests
{
    private readonly TestPlayer _player = new TestPlayer();
    private readonly EventBag _eventBag = new EventBag();

    private static TestRecipe CreateRecipe(CharacterSkill? skill = null)
    {
        return new TestRecipe
        {
            QualitySkill = skill,
            Requirements = new CraftingRequirement[]
            {
                new IngredientRequirement(typeof(TestGroup), 2),
                new IngredientRequirement(typeof(TestContainerItem), 1, affectsQuality: false),
            },
        };
    }

    [Fact]
    public void GetBonus_WithoutSkills_IsZero()
    {
        Assert.Equal(0f, CraftingQuality.GetBonus(_player, CreateRecipe()));
    }

    [Fact]
    public void GetBonus_IsAQuarterOfTheCraftingPower_MoreWithItsAttribute()
    {
        _player.AlterBaseSkill(CharacterSkill.Crafting, 40, _eventBag);
        _player.AlterAttribute(CharacterAttribute.Dexterity, 10, _eventBag);

        Assert.Equal(11f, CraftingQuality.GetBonus(_player, CreateRecipe()), 3);
    }

    [Fact]
    public void GetBonus_UsesTheAttributeOfTheRecipe()
    {
        _player.AlterBaseSkill(CharacterSkill.Crafting, 40, _eventBag);
        _player.AlterAttribute(CharacterAttribute.Intelligence, 50, _eventBag);
        TestRecipe recipe = new TestRecipe { QualityAttribute = CharacterAttribute.Intelligence };

        Assert.Equal(15f, CraftingQuality.GetBonus(_player, recipe), 3);
    }

    [Fact]
    public void GetBonus_AddsHalfOfTheSkillOfTheRecipe()
    {
        _player.AlterBaseSkill(CharacterSkill.Swords, 30, _eventBag);

        Assert.Equal(15f, CraftingQuality.GetBonus(_player, CreateRecipe(CharacterSkill.Swords)), 3);
        Assert.Equal(0f, CraftingQuality.GetBonus(_player, CreateRecipe()));
    }

    [Theory]
    [InlineData(1000, 100f)]
    [InlineData(-50, 0f)]
    public void GetBonus_IsFrom0To100(int craftingPower, float expected)
    {
        _player.AlterStat(CharacterStat.CraftingPower, craftingPower, _eventBag);

        Assert.Equal(expected, CraftingQuality.GetBonus(_player, CreateRecipe()));
    }

    [Fact]
    public void GetQuality_IsTheAverageOfTheIngredientsThatCount_WithTheBonus()
    {
        _player.AlterBaseSkill(CharacterSkill.Crafting, 40, _eventBag);
        List<Item> items = new List<Item> { new TestIngredient(quality: 40), new OtherTestIngredient(quality: 60), new TestContainerItem() };

        Assert.Equal(55, CraftingQuality.GetQuality(_player, CreateRecipe(), items));
    }

    [Fact]
    public void GetQuality_NeverPasses100()
    {
        _player.AlterStat(CharacterStat.CraftingPower, 1000, _eventBag);
        List<Item> items = new List<Item> { new TestIngredient(quality: 90), new TestIngredient(quality: 90) };

        Assert.Equal(100, CraftingQuality.GetQuality(_player, CreateRecipe(), items));
    }

    [Fact]
    public void GetCondition_IsTheAverageOfTheIngredientsThatCount()
    {
        List<Item> items = new List<Item> { new TestIngredient(condition: 20), new TestIngredient(condition: 51), new TestContainerItem() };

        Assert.Equal(35, CraftingQuality.GetCondition(CreateRecipe(), items));
    }
}
