using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.States;

namespace ConsoleRoguelike.GameRules.Tests.Characters;

/// <summary>
/// The three ways in which a player knows a recipe.
/// </summary>
public class PlayerCharacterRecipesTests
{
    private readonly TestPlayer _player = new TestPlayer();
    private readonly EventBag _eventBag = new EventBag();

    private static TestRecipe CreateUnlockedRecipe()
    {
        return new TestRecipe { UnlockedBy = new[] { new SkillRequirement(CharacterSkill.Swords, 5), new SkillRequirement(CharacterSkill.Crafting, 2) } };
    }

    [Fact]
    public void KnowsRecipe_WithoutAWayToKnowIt_IsFalse()
    {
        Assert.False(_player.KnowsRecipe(new TestRecipe()));
    }

    [Fact]
    public void KnowsRecipe_KnownFromTheStart_IsTrueWithoutLearningIt()
    {
        TestRecipe recipe = new TestRecipe { IsKnownFromStart = true };

        Assert.True(_player.KnowsRecipe(recipe));
        Assert.False(_player.HasLearnedRecipe(recipe));
    }

    [Theory]
    [InlineData(5, 2, true)]
    [InlineData(4, 2, false)]
    [InlineData(5, 1, false)]
    public void KnowsRecipe_UnlockedBySkills_NeedsAllOfThem(int swords, int crafting, bool expected)
    {
        _player.AlterBaseSkill(CharacterSkill.Swords, swords, _eventBag);
        _player.AlterBaseSkill(CharacterSkill.Crafting, crafting, _eventBag);

        Assert.Equal(expected, _player.KnowsRecipe(CreateUnlockedRecipe()));
    }

    [Fact]
    public void KnowsRecipe_SkillBonuses_DontUnlockIt()
    {
        _player.AlterBonusSkill(CharacterSkill.Swords, 50, _eventBag);
        _player.AlterBonusSkill(CharacterSkill.Crafting, 50, _eventBag);

        Assert.False(_player.KnowsRecipe(CreateUnlockedRecipe()));
    }

    [Fact]
    public void LearnRecipe_TeachesItWhateverTheSkills()
    {
        TestRecipe recipe = CreateUnlockedRecipe();

        _player.LearnRecipe(recipe, _eventBag);

        Assert.True(_player.HasLearnedRecipe(new TestRecipe()));
        Assert.True(_player.KnowsRecipe(recipe));
        Assert.Same(recipe, Assert.Single(_eventBag.Events.OfType<CharacterLearnedRecipeEvent>()).Recipe);
    }

    [Fact]
    public void LearnRecipe_AgainChangesNothing()
    {
        _player.LearnRecipe(new TestRecipe(), _eventBag);
        _player.LearnRecipe(new TestRecipe(), _eventBag);

        Assert.Single(_eventBag.Events.OfType<CharacterLearnedRecipeEvent>());
    }

    [Fact]
    public void CaptureState_KeepsTheLearnedRecipesAndTheSignatures()
    {
        TestProduct product = new TestProduct(Guid.NewGuid(), new ItemCondition(50), new ItemQuality(50));
        product.SetCrafterName("Ana");
        _player.LearnRecipe(new TestRecipe(), _eventBag);
        StateWriter playerWriter = new StateWriter();
        StateWriter productWriter = new StateWriter();

        _player.CaptureState(playerWriter);
        product.CaptureState(productWriter);

        Assert.Single((System.Collections.IList)playerWriter.Values["learnedRecipes"]);
        Assert.Equal("Ana", productWriter.Values["crafterName"]);
    }
}
