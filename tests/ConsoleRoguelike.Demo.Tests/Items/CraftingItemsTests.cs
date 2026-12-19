using ConsoleRoguelike.Demo.Items.Instances.Recipes;
using ConsoleRoguelike.Demo.Items.Instances.Ingots;
using ConsoleRoguelike.Demo.Crafting.Recipes;
using ConsoleRoguelike.Demo.Items.Recipes;
using ConsoleRoguelike.GameRules.Crafting;

namespace ConsoleRoguelike.Demo.Tests.Items;

/// <summary>
/// The items of crafting: the ones that give sources, and the recipes to read.
/// </summary>
public class CraftingItemsTests
{
    private readonly EventBag _eventBag = new EventBag();
    private readonly Hero _hero = new Hero(Guid.NewGuid(), "Ana", 100);
    private readonly World _world;

    public CraftingItemsTests()
    {
        _world = new TestWorldBuilder().WithInhabitant(_hero, new Point(5, 5)).Build();
    }

    private T Give<T>(int condition = 100, int quality = 50) where T : Item
    {
        T item = (T)Activator.CreateInstance(typeof(T), Guid.NewGuid(), new ItemCondition(condition), new ItemQuality(quality));
        _hero.AddItem(item);
        return item;
    }

    [Fact]
    public void Torch_GivesFireAndWearsOut()
    {
        Torch torch = Give<Torch>(condition: 30);

        torch.OnUsedForCrafting(_hero, _world, _eventBag);

        Assert.True(torch.Provides(CraftingSource.Fire));
        Assert.False(torch.Provides(CraftingSource.Water));
        Assert.Equal(20, torch.Condition.CurrentValue);
        Assert.True(_hero.HasItem(torch));
    }

    [Fact]
    public void Torch_WornOutWhileEquipped_IsGoneWithItsVision()
    {
        Torch torch = Give<Torch>(condition: 10);
        _hero.EquipItem(torch, BodyPart.OffHand, _eventBag);
        Assert.Equal(BaseCharacter.BaseVisionRange + 1, _hero.VisionRange);

        torch.OnUsedForCrafting(_hero, _world, _eventBag);

        Assert.False(_hero.HasItem(torch));
        Assert.Null(_hero.GetEquipment(BodyPart.OffHand));
        Assert.Equal(BaseCharacter.BaseVisionRange, _hero.VisionRange);
    }

    [Fact]
    public void Torch_RestoredFromItsState_HasItsBonusOnce()
    {
        Torch restored = (Torch)CapturedStates.AssertRoundTrip((Entity)Give<Torch>());

        Assert.Single(restored.CharacterMutators);
    }

    [Fact]
    public void WaterFlask_GivesWaterAndLeavesAnEmptyFlask()
    {
        WaterFlask flask = Give<WaterFlask>(condition: 70, quality: 40);

        flask.OnUsedForCrafting(_hero, _world, _eventBag);

        EmptyFlask empty = Assert.IsType<EmptyFlask>(Assert.Single(_hero.GetItems()));
        Assert.True(flask.Provides(CraftingSource.Water));
        Assert.Equal((70, 40), (empty.Condition.CurrentValue, empty.Quality.CurrentValue));
    }

    [Fact]
    public void RecipeItem_Read_TeachesItAndIsUsedUp()
    {
        MeatStewRecipeItem recipeItem = Give<MeatStewRecipeItem>();
        UseItemOnSelfAction action = new UseItemOnSelfAction(recipeItem);
        Assert.IsType<SuccessfulActionResult>(action.Validate(_hero, _world));

        action.Perform(_hero, _world, _eventBag);

        Assert.True(action.ConsumesTurn);
        Assert.True(_hero.KnowsRecipe(recipeItem.Recipe));
        Assert.Empty(_hero.GetItems());
        Assert.Single(_eventBag.Events.OfType<CharacterLearnedRecipeEvent>());
    }

    [Fact]
    public void RecipeItem_DoesntNeedTheSkill()
    {
        GreatSwordRecipeItem recipeItem = Give<GreatSwordRecipeItem>();

        recipeItem.Use(_hero, _world, _eventBag);

        Assert.True(_hero.KnowsRecipe(recipeItem.Recipe));
    }

    [Fact]
    public void RecipeItem_AlreadyKnown_CantBeRead()
    {
        LongSwordRecipeItem recipeItem = Give<LongSwordRecipeItem>();
        _hero.AlterBaseSkill(CharacterSkill.Smithing, 15, _eventBag);

        Assert.IsType<RecipeAlreadyKnownResult>(recipeItem.ValidateUse(_hero, _world));
    }

    [Fact]
    public void RecipeItem_OnlyPlayersReadIt()
    {
        BaseRecipeItem recipeItem = Give<BeerRecipeItem>();

        Assert.IsType<InvalidPerformerResult>(recipeItem.ValidateUse(new Blacksmith(Guid.NewGuid(), "Rickard"), _world));
    }

    [Fact]
    public void Player_RestoredFromItsState_KeepsWhatItLearnedAndTheSignatures()
    {
        Give<BeerRecipeItem>().Use(_hero, _world, _eventBag);
        Item signed = Give<Torch>();
        signed.SetCrafterName("Ana");

        Hero restored = (Hero)CapturedStates.AssertRoundTrip((Entity)_hero);

        Assert.True(restored.HasLearnedRecipe(new BeerRecipeItem(Guid.NewGuid(), new ItemCondition(1), new ItemQuality(1)).Recipe));
        Assert.Equal("Ana", restored.GetItems().OfType<Torch>().Single().CrafterName);
    }

    [Fact]
    public void CraftAction_AwardForSwordAndCrafting_UsesDistinctSkills()
    {
        Hero hero = new Hero(Guid.NewGuid(), "Ana", 100);
        hero.AlterBaseSkill(CharacterSkill.Swords, 5, _eventBag);
        List<Item> ingots = new List<Item>
        {
            new IronIngot(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(50)),
            new IronIngot(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(50))
        };
        foreach (Item ingot in ingots)
            hero.AddItem(ingot);
        World world = new TestWorldBuilder().WithInhabitant(hero, new Point(5, 5)).WithTile(new Point(5, 6), Tile.Anvil).Build();
        CraftAction action = new CraftAction(new ShortSwordRecipe(), ingots);
        Assert.IsType<SuccessfulActionResult>(action.Validate(hero, world));

        action.Perform(hero, world, _eventBag);

        Assert.IsType<ShortSword>(Assert.Single(hero.GetItems()));
        Assert.Equal(0, SkillExperience.CurrentXp(hero.GetBaseSkill(CharacterSkill.Swords)));
        Assert.Equal(16, SkillExperience.CurrentXp(hero.GetBaseSkill(CharacterSkill.Smithing)));
    }
}
