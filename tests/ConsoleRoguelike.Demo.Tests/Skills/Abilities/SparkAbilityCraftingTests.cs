using ConsoleRoguelike.Demo.Crafting.Recipes;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Demo.Tests.Skills.Abilities;

/// <summary>
/// Spark as a source of fire.
/// </summary>
public class SparkAbilityCraftingTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly Hero _hero = new Hero(Guid.NewGuid(), "Ana", 100);
    private readonly RawMeat _meat = new RawMeat(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(50));
    private readonly World _world;

    public SparkAbilityCraftingTests()
    {
        _world = new TestWorldBuilder().WithAbilities(new SparkAbility()).WithInhabitant(_hero, new Point(5, 5)).Build();
        _hero.AddItem(_meat);
    }

    [Fact]
    public void CraftingCosts_AreWhatCastingItCosts()
    {
        SparkAbility spark = new SparkAbility();

        Assert.Equal(spark.AbilityCosts, spark.CraftingCosts);
        Assert.True(spark.Provides(CraftingSource.Fire));
    }

    [Fact]
    public void WithTheSkillAndTheMana_CooksForWhatItCosts_WithoutBeingCast()
    {
        _hero.AlterBaseSkill(CharacterSkill.RedMagic, 1, _eventBag);
        _hero.AlterResourceCurrentValue(CharacterResource.RedMana, 1, _eventBag);
        CraftAction action = new CraftAction(new CookedMeatRecipe(), new List<Item> { _meat });
        Assert.IsType<SuccessfulActionResult>(action.Validate(_hero, _world));

        action.Perform(_hero, _world, _eventBag);

        Assert.Equal(0, _hero.GetResourceCurrentValue(CharacterResource.RedMana));
        Assert.IsType<CookedMeat>(Assert.Single(_hero.GetItems()));
        Assert.Empty(_eventBag.Events.OfType<SparkAbilityEvent>());
        Assert.Equal(8, SkillExperience.CurrentXp(_hero.GetBaseSkill(CharacterSkill.RedMagic)));
        Assert.Equal(16, SkillExperience.CurrentXp(_hero.GetBaseSkill(CharacterSkill.Crafting)));
    }

    [Fact]
    public void WithoutTheSkill_IsntFire()
    {
        CraftAction action = new CraftAction(new CookedMeatRecipe(), new List<Item> { _meat });

        Assert.IsType<CraftingSourceNotFoundResult>(action.Validate(_hero, _world));
    }
}
