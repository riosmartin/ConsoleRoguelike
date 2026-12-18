using ConsoleRoguelike.Application.Localization;
using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Inhabitants.Campfires;
using ConsoleRoguelike.Demo.Items.Instances;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.Demo.Items.Instances.Ingots;
using ConsoleRoguelike.Demo.Items.Instances.Recipes;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Engine.Time;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Screens.Crafting;

/// <summary>
/// The crafting screen of the real <see cref="RootScreen"/>. Its list starts with Survival and its three recipes, and then Food
/// with Cooked Fish, Cooked Meat and Meat Stew.
/// </summary>
[Collection(SadConsoleCollection.Name)]
public class CraftingScreenTests
{
    private const int CookedMeatRow = 6;
    private const int MeatStewRow = 7;

    private static readonly Point Around = new Point(6, 6);

    private readonly TestWorldBuilder _builder = new TestWorldBuilder();
    private readonly EventBag _eventBag = new EventBag();

    private Hero Hero => _builder.Hero;

    private RootScreen Open()
    {
        RootScreen root = GameScreens.Create(_builder.Build());
        GameScreens.Press(root, Keys.C);
        return root;
    }

    private static void Select(RootScreen root, int row)
    {
        //The first press selects the first row.
        for (int i = 0; i <= row; i++)
        {
            GameScreens.Press(root, Keys.S);
        }
    }

    private static void Release(RootScreen root)
    {
        root.ProcessKeyboard(KeyboardInput.Press());
    }

    private static string Text(RootScreen root)
    {
        return ScreenText.All(root.CraftingScreen);
    }

    private T Give<T>(int quality = 50) where T : Item
    {
        return CraftingFixtures.Give<T>(Hero, quality);
    }

    [Fact]
    public void C_OpensIt_AndCOrEscapeClosesIt()
    {
        RootScreen root = Open();
        Assert.Same(root.CraftingScreen, root.ActiveScreen);

        GameScreens.Press(root, Keys.C);
        Assert.Same(root.MainScreen, root.ActiveScreen);

        GameScreens.Press(root, Keys.C);
        GameScreens.Press(root, Keys.Escape);
        Assert.Same(root.MainScreen, root.ActiveScreen);
    }

    [Fact]
    public void C_OfADeadHero_DoesNothing()
    {
        Hero friend = new Hero(Guid.NewGuid(), "Bo", 100);
        World world = _builder.WithPlayer(friend, new Point(9, 9)).Build();
        world.SetTimeMode(TimeMode.TurnBased);
        RootScreen root = GameScreens.Create(new TestGameSession(world));
        Hero.Die(world, _eventBag);

        GameScreens.Press(root, Keys.C);

        Assert.Same(root.MainScreen, root.ActiveScreen);
    }

    [Fact]
    public void List_ShowsEveryRecipeByCategory_WithHowManyAreKnown()
    {
        string text = Text(Open());

        foreach (string expected in new[] { "Survival", "Food", "Drinks", "Alchemy", "Wands", "Swords", "Ingots", "Cooked Fish", "Cooked Meat", "Beer", "3/3", "2/3", "0/3" })
        {
            Assert.Contains(expected, text);
        }
        Assert.Contains("8 recipes known, 0 craftable", text);
    }

    [Fact]
    public void R_HidesAndShowsTheUnknownRecipes()
    {
        RootScreen root = Open();

        GameScreens.Press(root, Keys.R);
        Assert.DoesNotContain("Beer", Text(root));
        Assert.Contains("Cooked Meat", Text(root));
        Assert.Contains("[R] Show unknown recipes", Text(root));

        Release(root);
        GameScreens.Press(root, Keys.R);
        Assert.Contains("Beer", Text(root));
    }

    [Fact]
    public void V_ShowsOnlyWhatCanBeCraftedNow()
    {
        _builder.WithTile(Around, Tile.Hearth);
        Give<RawMeat>();
        RootScreen root = Open();

        GameScreens.Press(root, Keys.V);
        Assert.Contains("Cooked Meat", Text(root));
        Assert.DoesNotContain("Campfire Kit", Text(root));
        Assert.DoesNotContain("Beer", Text(root));
        Assert.Contains("[V] Only craftable: on", Text(root));

        Release(root);
        GameScreens.Press(root, Keys.V);
        Assert.Contains("Beer", Text(root));
    }

    [Fact]
    public void V_WithNothingToCraft_SaysThereIsNothingToShow()
    {
        RootScreen root = Open();

        GameScreens.Press(root, Keys.V);

        Assert.Contains("No recipes to show", Text(root));
    }

    [Fact]
    public void Toggles_StayWhenTheScreenOpensAgain()
    {
        RootScreen root = Open();
        GameScreens.Press(root, Keys.R);
        GameScreens.Press(root, Keys.Escape);

        GameScreens.Press(root, Keys.C);

        Assert.DoesNotContain("Beer", Text(root));
    }

    [Fact]
    public void Details_ShowWhatIsMadeAndWhatWouldBeUsed()
    {
        _builder.WithTile(Around, Tile.Hearth);
        Give<RawMeat>(quality: 60);
        RootScreen root = Open();

        Select(root, CookedMeatRow);

        string text = Text(root);
        foreach (string expected in new[] { "[Makes]", "Quality 60 (+0% from crafting)", "[Requires]", "1 / 1", "uses: Raw Meat", "Hearth, nearby", "[F] Craft" })
        {
            Assert.Contains(expected, text);
        }
    }

    [Fact]
    public void Details_SayWhatIsMissing()
    {
        RootScreen root = Open();

        Select(root, CookedMeatRow);

        string text = Text(root);
        Assert.Contains("0 / 1", text);
        Assert.Contains("needs hearth, campfire, torch, Spark", text);
        Assert.Contains("Missing: Raw Meat", text);
        Assert.DoesNotContain("[F] Craft", text);
    }

    [Fact]
    public void Details_OfAnUnknownRecipe_ShowWhatItNeedsAndHowToLearnIt()
    {
        RootScreen root = Open();

        Select(root, MeatStewRow);

        string text = Text(root);
        Assert.Contains("Any vegetable", text);
        Assert.Contains("0 / 4", text);
        Assert.Contains("Read its recipe to learn it", text);
    }

    [Fact]
    public void Details_OfARecipeThatASkillUnlocks_SayTheSkill()
    {
        RootScreen root = Open();

        //The last sword recipe has the highest skill requirement.
        Select(root, 17);

        Assert.Contains("Learn it with Swords 25, or read its recipe", Text(root));
    }

    [Fact]
    public void Details_OfSpark_ShowItAsTheFire()
    {
        Hero.AlterBaseSkill(CharacterSkill.RedMagic, 1, _eventBag);
        Hero.AlterResourceCurrentValue(CharacterResource.RedMana, 1, _eventBag);
        Give<RawMeat>();
        RootScreen root = Open();

        Select(root, CookedMeatRow);

        Assert.Contains("Spark, 1", Text(root));
        Assert.Contains("[F] Craft", Text(root));
    }

    [Fact]
    public void Details_OfACategory_SayHowManyAreKnownAndCraftable()
    {
        RootScreen root = Open();

        Select(root, 0);

        Assert.Contains("Known: 3 of 3", Text(root));
        Assert.Contains("Can be crafted now: 0", Text(root));
    }

    [Fact]
    public void F_Crafts_SignsItAndKeepsTheScreenOpen()
    {
        _builder.WithTile(Around, Tile.Hearth);
        Give<RawMeat>();
        RootScreen root = Open();
        Select(root, CookedMeatRow);

        GameScreens.Press(root, Keys.F);

        CookedMeat meat = Assert.Single(Hero.GetItems().OfType<CookedMeat>());
        Assert.Equal(Hero.Name, meat.CrafterName);
        Assert.Same(root.CraftingScreen, root.ActiveScreen);
        Assert.Contains("You crafted", GameScreens.LogText(root));
        //It follows the world, with the same recipe selected.
        Assert.Contains("Missing: Raw Meat", Text(root));
    }

    [Fact]
    public void F_Held_CraftsOnlyOne()
    {
        _builder.WithTile(Around, Tile.Hearth);
        Give<RawMeat>();
        Give<RawMeat>();
        RootScreen root = Open();
        Select(root, CookedMeatRow);

        GameScreens.Press(root, Keys.F);
        //The repeats of a key that is still down arrive as more presses.
        GameScreens.Press(root, Keys.F);
        Assert.Single(Hero.GetItems().OfType<CookedMeat>());

        Release(root);
        GameScreens.Press(root, Keys.F);
        Assert.Equal(2, Hero.GetItems().OfType<CookedMeat>().Count());
    }

    [Fact]
    public void F_OnAnUnknownRecipe_DoesNothing()
    {
        _builder.WithTile(Around, Tile.Hearth).WithTile(new Point(4, 4), Tile.Water);
        Give<RawMeat>();
        for (int i = 0; i < 4; i++)
        {
            Give<Onion>();
        }
        RootScreen root = Open();
        Select(root, MeatStewRow);

        GameScreens.Press(root, Keys.F);

        Assert.Equal(5, Hero.GetItems().Count);
    }

    [Fact]
    public void F_WithTheCraftableFilter_DoesntPassTheSelectionToAnotherRecipe()
    {
        _builder.WithTile(Around, Tile.Hearth);
        Give<RawMeat>();
        Give<WoodLog>();
        Give<WoodLog>();
        RootScreen root = Open();
        Select(root, CookedMeatRow);
        GameScreens.Press(root, Keys.V);
        Assert.Contains("[F] Craft", Text(root));

        GameScreens.Press(root, Keys.F);
        Release(root);
        GameScreens.Press(root, Keys.F);

        Assert.Contains("No recipe selected", Text(root));
        Assert.Equal(2, Hero.GetItems().OfType<WoodLog>().Count());
        Assert.Single(Hero.GetItems().OfType<CookedMeat>());
    }

    [Fact]
    public void E_SwitchesTheIngredientsThatWouldBeUsed()
    {
        _builder.WithTile(Around, Tile.Hearth);
        Give<RawMeat>(quality: 20);
        Give<RawMeat>(quality: 90);
        RootScreen root = Open();
        Select(root, CookedMeatRow);
        Assert.Contains("Quality 20", Text(root));

        GameScreens.Press(root, Keys.E);

        Assert.Contains("Quality 90", Text(root));
        Assert.Contains("[E] Ingredients: most valuable", Text(root));
    }

    [Fact]
    public void Collapsed_StaysCollapsedWhenTheWorldChanges()
    {
        RootScreen root = Open();
        Select(root, 0);
        GameScreens.Press(root, Keys.A);
        Assert.DoesNotContain("Campfire Kit", Text(root));

        root.OnWorldUpdated();

        Assert.DoesNotContain("Campfire Kit", Text(root));
    }

    [Fact]
    public void AnExpiredFire_IsNoticedWhileTheScreenIsOpen()
    {
        Campfire campfire = new Campfire(Guid.NewGuid(), 300);
        _builder.WithInhabitant(campfire, Around);
        Give<RawMeat>();
        RootScreen root = Open();
        Select(root, CookedMeatRow);
        Assert.Contains("Campfire, nearby", Text(root));

        root.World.CurrentMap.RemoveInhabitant(campfire);
        root.OnWorldUpdated();

        Assert.Contains("Missing: Fire", Text(root));
    }

    [Fact]
    public void Continuous_ShowsWhatIsQueuedUntilTheTick()
    {
        _builder.WithTile(Around, Tile.Hearth);
        Give<RawMeat>();
        World world = _builder.Build();
        world.SetTimeMode(TimeMode.Continuous);
        LocalGameSession session = new LocalGameSession(world, new ConsoleRoguelike.Shared.Logging.NullLogger());
        RootScreen root = GameScreens.Create(session);
        GameScreens.Press(root, Keys.C);
        Select(root, CookedMeatRow);

        GameScreens.Press(root, Keys.F);
        root.CraftingScreen.Update(TimeSpan.FromMilliseconds(16));
        Assert.Contains("Queued: Cooked Meat", Text(root));

        session.Tick();
        GameLoop.Settle(root);
        root.CraftingScreen.Update(TimeSpan.FromMilliseconds(16));
        Assert.DoesNotContain("Queued", Text(root));
        Assert.Single(Hero.GetItems().OfType<CookedMeat>());
    }

    [Fact]
    public void Opening_CancelsAQueuedStep()
    {
        World world = _builder.Build();
        world.SetTimeMode(TimeMode.Continuous);
        RootScreen root = GameScreens.Create(new LocalGameSession(world, new ConsoleRoguelike.Shared.Logging.NullLogger()));
        root.Session.SubmitAction(new WalkAction(new Point(1, 0)));

        GameScreens.Press(root, Keys.C);

        Assert.IsType<PassAction>(root.Session.QueuedAction);
    }

    [Fact]
    public void Travelling_ClosesIt()
    {
        RootScreen root = Open();
        TileMap map = new TileMap(new Tile[200, 60]);

        root.World.ChangeMap(map, new Point(5, 5), Hero);
        root.OnWorldUpdated();

        Assert.Same(root.MainScreen, root.ActiveScreen);
    }

    [Fact]
    public void Reading_MarksItAsNewUntilItIsSelected_AndLogsItOnce()
    {
        MeatStewRecipeItem recipeItem = Give<MeatStewRecipeItem>();
        RootScreen root = GameScreens.Create(_builder.Build());

        root.Session.SubmitAction(new UseItemOnSelfAction(recipeItem));
        GameLoop.Settle(root);
        GameScreens.Press(root, Keys.C);

        Assert.Contains("You learned to craft: Meat Stew", GameScreens.LogText(root));
        Assert.DoesNotContain("unlocked", GameScreens.LogText(root));
        Assert.Contains(ScreenText.Lines(root.CraftingScreen), x => x.Contains("Meat Stew") && x.Contains("New"));

        Select(root, MeatStewRow);

        Assert.DoesNotContain(ScreenText.Lines(root.CraftingScreen), x => x.Contains("Meat Stew") && x.Contains("New"));
    }

    [Fact]
    public void ASkillThatUnlocksARecipe_IsLogged()
    {
        RootScreen root = GameScreens.Create(_builder.Build());

        Hero.AlterBaseSkill(CharacterSkill.Swords, 5, _eventBag);
        root.OnWorldUpdated();

        Assert.Contains("Your skills unlocked a new recipe: Short Sword", GameScreens.LogText(root));
    }

    /// <summary>
    /// The longest details, with everything there: the panel doesn't scroll.
    /// </summary>
    [Theory]
    [InlineData("en")]
    [InlineData("es")]
    public void Details_OfEveryRecipe_FitInThePanel(string language)
    {
        try
        {
            GameTexts.Instance.SetLanguage(language);
            Hero.AlterBaseSkill(CharacterSkill.Swords, 25, _eventBag);
            Hero.AlterBaseSkill(CharacterSkill.RedMagic, 10, _eventBag);
            Hero.AlterResourceCurrentValue(CharacterResource.RedMana, 10, _eventBag);
            World world = _builder.WithTile(new Point(4, 4), Tile.Anvil).Build();
            foreach (Recipe recipe in world.Properties.CraftingRecipes.GetAllRecipes())
            {
                Hero.LearnRecipe(recipe, _eventBag);
            }
            Give<RawMeat>(); Give<Onion>(); Give<Garlic>(); Give<Potato>(); Give<Carrot>();
            Give<Torch>(); Give<WaterFlask>(); Give<WoodLog>(); Give<WoodLog>(); Give<EmptyFlask>(); Give<Hop>(); Give<Yeast>();
            for (int i = 0; i < 5; i++)
            {
                Give<SteelIngot>(); Give<BlueBerry>();
            }
            RootScreen root = GameScreens.Create(world);
            GameScreens.Press(root, Keys.C);

            //6 categories and 11 recipes.
            for (int row = 0; row < 17; row++)
            {
                GameScreens.Press(root, Keys.S);
                Assert.InRange(GetLastRow(root.CraftingScreen), 0, 40);
            }
        }
        finally
        {
            GameTexts.Instance.SetLanguage("en");
        }
    }

    private static int GetLastRow(IScreenObject screen)
    {
        IEnumerable<int> rows = screen.SadComponents.OfType<SadConsole.UI.ControlHost>().SelectMany(x => x).Select(x => x.Position.Y);

        return rows.Concat(screen.Children.Select(GetLastRow)).DefaultIfEmpty(0).Max();
    }
}
