using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.GameRules.Tests.Crafting;

public class CraftingRecipesTests
{
    [Fact]
    public void Constructor_Null_Throws()
    {
        Assert.Throws<ArgumentNullException>("recipes", () => new CraftingRecipes(null));
    }

    [Fact]
    public void GetAllRecipes_AreByCategoryAndThenByTheSkillToUnlockThem()
    {
        TestRecipe sword = new TestRecipe { Category = RecipeCategory.Swords };
        TestRecipe hard = new TestRecipe { Category = RecipeCategory.Food, UnlockedBy = new[] { new SkillRequirement(CharacterSkill.Crafting, 20) } };
        TestRecipe easy = new TestRecipe { Category = RecipeCategory.Food };

        Assert.Equal(new[] { easy, hard, sword }, new CraftingRecipes(new[] { sword, hard, easy }).GetAllRecipes());
    }
}
