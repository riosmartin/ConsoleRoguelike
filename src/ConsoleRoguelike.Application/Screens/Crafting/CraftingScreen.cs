using ConsoleRoguelike.Application.Screens.Crafting.Details;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Crafting;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Crafting;

public class CraftingScreen : MarginContainer, TopLevelScreen
{
    public delegate void OnCloseSignalEvent();
    public event OnCloseSignalEvent OnCloseSignal;

    private readonly World _world;
    private readonly RootScreen _rootScreen;
    private readonly PlayerCharacter _hero;
    private readonly CraftingOptions _options;
    private readonly CraftingListFooter _footer;
    private readonly CraftingListScreen _craftingListScreen;
    private readonly ListDetailsScreen<RecipeCategoryWithRecipes, RecipeEntry> _craftingDetailsScreen;
    private readonly HashSet<Type> _newRecipes = new HashSet<Type>();
    private RecipeEntry _selectedEntry;
    private bool _craftKeyHeld;
    private bool _showsQueued;

    public CraftingScreen(World world, RootScreen rootScreen) : base("", new ScreenSurface(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2))
    {
        _world = world;
        _rootScreen = rootScreen;
        _hero = rootScreen.Session.Hero;
        UseMouse = false;

        _options = new CraftingOptions();
        _footer = new CraftingListFooter();
        _craftingListScreen = new CraftingListScreen(RootScreen.ScreenSize.X - 62, 41, _footer);

        CraftingOptionsWriter optionsWriter = new CraftingOptionsWriter(_options);

        List<ElementDetailsWriter<RecipeEntry>> recipeWriters = new List<ElementDetailsWriter<RecipeEntry>>()
        {
            new RecipeDetailsWriter(),
            new RecipeProductsWriter(),
            new RecipeRequirementsWriter(),
            new RecipeActionsWriter(rootScreen.Session),
            optionsWriter,
        };

        List<ElementDetailsWriter<RecipeCategoryWithRecipes>> parentWriters = new List<ElementDetailsWriter<RecipeCategoryWithRecipes>>()
        {
            new RecipeCategoryDetailsWriter(),
            optionsWriter,
        };

        CraftingNullDetailsWriter nullWriter = new CraftingNullDetailsWriter(_craftingListScreen, optionsWriter);
        _craftingDetailsScreen = new ListDetailsScreen<RecipeCategoryWithRecipes, RecipeEntry>(49, 41, parentWriters, recipeWriters, null, nullWriter, _hero, world,
            parentKey: category => category.Category, childKey: entry => entry.Recipe.GetType());
        _craftingDetailsScreen.Position = new Point(_craftingListScreen.Width + 1, 0);

        _craftingListScreen.OnSelectedRowsUpdated += OnSelectionUpdated;

        ContainedScreen.Children.Add(_craftingDetailsScreen);
        ContainedScreen.Children.Add(_craftingListScreen);
    }

    public void SetRecipes()
    {
        _craftKeyHeld = GameHost.Instance.Keyboard.KeysDown.Any(x => x.Key == Keys.F);
        FillList(keepView: false);
    }

    public void RefreshRecipes()
    {
        FillList(keepView: true);
    }

    /// <summary>
    /// Marks a recipe as new until it is selected. The mark isn't saved.
    /// </summary>
    public void MarkAsNew(Recipe recipe)
    {
        _newRecipes.Add(recipe.GetType());
    }

    private void FillList(bool keepView)
    {
        _showsQueued = IsCraftQueued();

        List<RecipeEntry> entries = _world.Properties.CraftingRecipes.GetAllRecipes().Select(CreateEntry).ToList();
        List<RecipeCategoryWithRecipes> categories = entries.GroupBy(x => x.Recipe.Category)
                                                            .Select(x => new RecipeCategoryWithRecipes(x.Key, x.ToList(), x.Where(_options.Shows).ToList()))
                                                            .Where(x => x.Children.Any())
                                                            .ToList();

        _footer.SetCounts(entries.Count(x => x.IsKnown), entries.Count(x => x.CanCraft));
        _craftingListScreen.SetRecipes(categories, keepView);
    }

    private RecipeEntry CreateEntry(Recipe recipe)
    {
        return new RecipeEntry(recipe,
                               CraftingPlanner.CreatePlan(_hero, recipe, _world, _options.Preference),
                               _hero.KnowsRecipe(recipe),
                               _newRecipes.Contains(recipe.GetType()));
    }

    private void OnSelectionUpdated(List<RecipeCategoryWithRecipes> selectedCategories, List<RecipeEntry> selectedEntries)
    {
        _selectedEntry = null;
        if (selectedEntries.Count == 1)
        {
            _selectedEntry = selectedEntries.First();
            if (_selectedEntry.IsNew)
            {
                _selectedEntry.IsNew = false;
                _newRecipes.Remove(_selectedEntry.Recipe.GetType());
                _craftingListScreen.RedrawRecipes();
            }
            _craftingDetailsScreen.PrintChild(_selectedEntry);
        }
        else if (selectedCategories.Count == 1)
            _craftingDetailsScreen.PrintParent(selectedCategories.First());
        else
            _craftingDetailsScreen.PrintNullSelection();
    }

    private bool IsCraftQueued()
    {
        return _rootScreen.Session.QueuedAction is CraftAction;
    }

    public override void Update(TimeSpan delta)
    {
        base.Update(delta);

        //It can change without an update, as when the action is sent or leaves the queue.
        if (!IsVisible || IsCraftQueued() == _showsQueued)
            return;

        _showsQueued = IsCraftQueued();
        _craftingListScreen.RefreshSelection();
    }

    private void Close()
    {
        OnCloseSignal.Invoke();
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        //Only the press crafts: the repeats would use up every ingredient.
        bool craftKeyPressed = !_craftKeyHeld && keyboard.IsKeyPressed(Keys.F);
        _craftKeyHeld = keyboard.KeysDown.Any(x => x.Key == Keys.F);

        if (keyboard.IsKeyPressed(Keys.Escape) || keyboard.IsKeyPressed(Keys.C))
        {
            Close();
            return true;
        }
        else if (_craftingListScreen.ProcessNavigation(keyboard))
        {
            return true;
        }
        else if (craftKeyPressed)
        {
            if (_rootScreen.IsInputBlocked)
                return true;

            if (_selectedEntry is not null && _selectedEntry.CanCraft)
            {
                _rootScreen.Session.SubmitAction(new CraftAction(_selectedEntry.Recipe, _selectedEntry.Plan.Items));
                return true;
            }
        }
        else if (keyboard.IsKeyPressed(Keys.E))
        {
            _options.TogglePreference();
            RefreshRecipes();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.R))
        {
            _options.ToggleUnknown();
            RefreshRecipes();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.V))
        {
            _options.ToggleOnlyCraftable();
            RefreshRecipes();
            return true;
        }

        return false;
    }
}
