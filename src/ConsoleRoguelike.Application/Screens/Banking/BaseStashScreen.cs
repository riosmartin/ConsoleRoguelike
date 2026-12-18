using ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Demo.Inhabitants.Banking;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Banking;

/// <summary>
/// One of the two ways of the party's stash: [B] moves the selected items, [G] asks for an amount of gold and [Q] switches
/// to the other way.
/// </summary>
public abstract class BaseStashScreen : MarginContainer, TopLevelScreen
{
    public delegate void OnSignalEvent();
    public event OnSignalEvent OnCloseSignal;
    public event OnSignalEvent OnSwitchSignal;
    public event OnSignalEvent OnGoldSignal;

    protected readonly RootScreen _rootScreen;
    private readonly StashListScreen _stashListScreen;
    private readonly ListDetailsScreen<ItemStack, Item> _itemDetailsScreen;
    private readonly StashModeScreen _stashModeScreen;
    private readonly StashFooter _footer;
    private List<Item> _selectedItems = new List<Item>();

    public BankVault Vault { get; private set; }

    /// <summary>
    /// The gold that can be moved this way.
    /// </summary>
    public abstract int AvailableGold { get; }

    protected BaseStashScreen(World world, RootScreen rootScreen, string title, string actionText, string goldText, string switchText)
        : base("", new ScreenSurface(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2))
    {
        _rootScreen = rootScreen;
        UseMouse = true;
        ContainedScreen.UseMouse = true;

        StashActionsWriter actionsWriter = new StashActionsWriter(actionText);
        _footer = new StashFooter(rootScreen.Session.Hero);

        _stashListScreen = new StashListScreen(title, RootScreen.ScreenSize.X - 62, 41, rootScreen.Session.Hero, _footer);
        List<ElementDetailsWriter<Item>> itemWriters = new List<ElementDetailsWriter<Item>>()
        {
            new CommonItemPropertiesWriter(),
            new EquipmentItemDetailsWriter(),
            new MeleeItemDetailsWriter(),
            new RangedItemDetailsWriter(),
            new UsableItemDetailsWriter(),
            new ArmorItemDetailsWriter(),
            actionsWriter
        };

        List<ElementDetailsWriter<ItemStack>> parentWriters = new List<ElementDetailsWriter<ItemStack>>()
        {
            new DefaultItemStackWriter(),
            actionsWriter
        };

        List<MultiSelectionDetailsWriter<ItemStack, Item>> multiSelectionWriters = new List<MultiSelectionDetailsWriter<ItemStack, Item>>()
        {
            new DefaultMultipleItemWriter(),
            actionsWriter
        };

        _itemDetailsScreen = new ListDetailsScreen<ItemStack, Item>(49, 36, parentWriters, itemWriters, multiSelectionWriters, new InventoryNullDetailsWriter(), rootScreen.Session.Hero, world);
        _itemDetailsScreen.Position = new Point(_stashListScreen.Width + 1, 0);

        _stashModeScreen = new StashModeScreen(goldText, switchText);
        _stashModeScreen.OnGoldSignal += () => OnGoldSignal?.Invoke();
        _stashModeScreen.OnSwitchSignal += () => OnSwitchSignal?.Invoke();
        _stashModeScreen.Position = (_itemDetailsScreen.Position.X, _itemDetailsScreen.Height);

        _stashListScreen.OnSelectedRowsUpdated += OnSelectedItemsUpdated;

        ContainedScreen.Children.Add(_itemDetailsScreen);
        ContainedScreen.Children.Add(_stashListScreen);
        ContainedScreen.Children.Add(_stashModeScreen);
    }

    protected abstract List<Item> GetItemsToMove();
    protected abstract CharacterAction CreateItemsAction(List<Item> items);
    protected abstract CharacterAction CreateGoldAction(int amount);

    public void OnSelectedItemsUpdated(List<ItemStack> selectedItemStacks, List<Item> selectedItems)
    {
        if (selectedItemStacks.Count == 0 && selectedItems.Count == 0)
            _itemDetailsScreen.PrintNullSelection();
        else if (selectedItemStacks.Count == 0 && selectedItems.Count == 1)
            _itemDetailsScreen.PrintChild(selectedItems.First());
        else if (selectedItemStacks.Count == 1 && selectedItems.Count < 2)
        {
            if (selectedItemStacks.First().Count() == 1)
                _itemDetailsScreen.PrintChild(selectedItemStacks.First().Children.First());
            else
                _itemDetailsScreen.PrintParent(selectedItemStacks.First());
        }
        else
            _itemDetailsScreen.PrintMultiselection(selectedItemStacks, selectedItems);

        _selectedItems = ItemSelectionUtils.GetItemsFromSelection(selectedItemStacks, selectedItems);
    }

    public void SetVault(BankVault vault)
    {
        Vault = vault;
        _footer.SetVault(vault);
        _stashListScreen.SetItems(GetItemsToMove());
    }

    /// <summary>
    /// Lists what there is now, as the other players share the stash.
    /// </summary>
    public void RefreshItems()
    {
        _stashListScreen.SetItems(GetItemsToMove(), keepView: true);
    }

    public void MoveGold(int amount)
    {
        _rootScreen.Session.SubmitAction(CreateGoldAction(amount));
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.Escape))
        {
            OnCloseSignal?.Invoke();
            return true;
        }
        else if (_stashListScreen.ProcessNavigation(keyboard))
        {
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.B))
        {
            if (_rootScreen.IsInputBlocked)
                return true;

            if (_selectedItems.Count > 0)
            {
                _rootScreen.Session.SubmitAction(CreateItemsAction(_selectedItems));
                return true;
            }
        }
        else if (keyboard.IsKeyPressed(Keys.G))
        {
            OnGoldSignal?.Invoke();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.Q))
        {
            OnSwitchSignal?.Invoke();
            return true;
        }

        return false;
    }
}
