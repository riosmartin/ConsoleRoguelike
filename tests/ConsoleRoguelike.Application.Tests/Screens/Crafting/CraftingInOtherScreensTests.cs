using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Main.States;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Combat.OnHitEffects;
using ConsoleRoguelike.Demo.Inhabitants.Campfires;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Recipes;
using ConsoleRoguelike.Demo.Items.Instances.Weapons.Swords;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Screens.Crafting;

/// <summary>
/// What crafting adds to the map and to the other screens.
/// </summary>
[Collection(SadConsoleCollection.Name)]
public class CraftingInOtherScreensTests
{
    private static readonly Point East = new Point(6, 5);

    private readonly TestWorldBuilder _builder = new TestWorldBuilder();
    private readonly EventBag _eventBag = new EventBag();

    private RootScreen OpenInventoryOnTheFirstItem()
    {
        RootScreen root = GameScreens.Create(_builder.Build());
        GameScreens.Press(root, Keys.I);
        GameScreens.Press(root, Keys.S);
        return root;
    }

    [Fact]
    public void Inventory_SaysWhoCraftedAnItem()
    {
        CraftingFixtures.Give<WoodLog>(_builder.Hero).SetCrafterName("Ana");

        Assert.Contains("Crafted by Ana", ScreenText.All(OpenInventoryOnTheFirstItem().InventoryScreen));
    }

    [Fact]
    public void Inventory_SaysWhereAnItemIsUsed_OnlyInKnownRecipes()
    {
        CraftingFixtures.Give<RawMeat>(_builder.Hero);

        string text = ScreenText.All(OpenInventoryOnTheFirstItem().InventoryScreen);

        Assert.Contains("Used in: Cooked Meat", text);
        Assert.DoesNotContain("Meat Stew", text);
    }

    [Fact]
    public void Inventory_AlsoSaysItForAStack()
    {
        CraftingFixtures.Give<RawMeat>(_builder.Hero);
        CraftingFixtures.Give<RawMeat>(_builder.Hero);

        Assert.Contains("Used in: Cooked Meat", ScreenText.All(OpenInventoryOnTheFirstItem().InventoryScreen));
    }

    [Fact]
    public void Inventory_SaysWhereASourceIsUsed()
    {
        CraftingFixtures.Give<Torch>(_builder.Hero);

        string text = ScreenText.All(OpenInventoryOnTheFirstItem().InventoryScreen);

        Assert.Contains("Used in:", text);
        Assert.Contains("Cooked Meat", text);
    }

    [Theory]
    [InlineData(0, false)]
    [InlineData(15, true)]
    public void Inventory_SaysWhenARecipeIsAlreadyKnown(int swords, bool known)
    {
        if (swords > 0)
            _builder.Hero.AlterBaseSkill(CharacterSkill.Smithing, swords, _eventBag);
        CraftingFixtures.Give<LongSwordRecipeItem>(_builder.Hero);

        string text = ScreenText.All(OpenInventoryOnTheFirstItem().InventoryScreen);

        Assert.Equal(known, text.Contains("Already learned"));
    }

    [Fact]
    public void ReadingAKnownRecipe_SaysItIsKnown()
    {
        _builder.Hero.AlterBaseSkill(CharacterSkill.Smithing, 15, _eventBag);
        LongSwordRecipeItem recipeItem = CraftingFixtures.Give<LongSwordRecipeItem>(_builder.Hero);
        RootScreen root = GameScreens.Create(_builder.Build());

        root.Session.SubmitAction(new UseItemOnSelfAction(recipeItem));
        GameLoop.Settle(root);

        Assert.Contains("You already know that recipe", GameScreens.LogText(root));
        Assert.True(_builder.Hero.HasItem(recipeItem));
    }

    [Fact]
    public void WalkingIntoACampfire_OnlySaysItIsInTheWay()
    {
        Campfire campfire = new Campfire(Guid.NewGuid(), 300);
        RootScreen root = GameScreens.Create(_builder.WithInhabitant(campfire, East).Build());

        GameScreens.Press(root, Keys.D);

        Assert.True(root.World.CurrentMap.InhabitantExists(campfire));
        Assert.Contains("Campfire is in your way", GameScreens.LogText(root));
    }

    [Fact]
    public void AttackingACampfire_PutsItOut_AndOnlyLogsThat()
    {
        Campfire campfire = new Campfire(Guid.NewGuid(), 300);
        RootScreen root = GameScreens.Create(_builder.WithInhabitant(campfire, East).Build());
        foreach (BodyPart hand in new[] { BodyPart.MainHand, BodyPart.OffHand })
        {
            ShortSword sword = new ShortSword(Guid.NewGuid(), new ItemCondition(100), new ItemQuality(50), Material.Iron);
            sword.AddOnHitEffect(new DealDamageOnHitEffect(DamageType.Magical, 5));
            _builder.Hero.AddItem(sword);
            _builder.Hero.EquipItem(sword, hand, new EventBag());
        }
        AttackState state = new AttackState(root.MainScreen, root.World, root);
        root.MainScreen.SetState(state);

        state.OnTileClicked(East);
        GameLoop.Settle(root);

        string log = GameScreens.LogText(root);
        Assert.False(root.MainScreen.MapScreen.InhabitantExists(campfire));
        Assert.Contains("You put out the campfire", log);
        Assert.DoesNotContain("Damage", log);
        Assert.DoesNotContain("On Hit", log);
    }

    [Fact]
    public void PlacingAKit_ShowsTheCampfireOnTheMap()
    {
        CampfireKit kit = CraftingFixtures.Give<CampfireKit>(_builder.Hero);
        RootScreen root = GameScreens.Create(_builder.Build());

        root.Session.SubmitAction(new UseItemOnTileAction(kit, East));
        GameLoop.Settle(root);

        Assert.True(root.MainScreen.MapScreen.InhabitantExists(root.World.CurrentMap.GetInhabitantAt(East)));
        Assert.Contains("You lit a campfire", GameScreens.LogText(root));
    }

    [Fact]
    public void AnExpiredCampfire_LeavesTheMap()
    {
        Campfire campfire = new Campfire(Guid.NewGuid(), 1);
        RootScreen root = GameScreens.Create(_builder.WithInhabitant(campfire, East).Build());

        GameScreens.Press(root, Keys.Space);

        Assert.False(root.World.CurrentMap.InhabitantExists(campfire));
        Assert.False(root.MainScreen.MapScreen.InhabitantExists(campfire));
    }
}
