using ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Stealing;

public class StealingScreen : MarginContainer, TopLevelScreen
{
    public delegate void OnCloseSignalEvent();
    public event OnCloseSignalEvent OnCloseSignal;

    private readonly World _world;
    private readonly GameSession _session;
    private readonly StealingListScreen _stealingListScreen;
    private readonly ListDetailsScreen<ItemStack, Item> _itemDetailsScreen;
    private List<Item> _selectedItems;
    private Stealable _target;

    public Stealable Target => _target;

    private readonly StealActionsSingleItemWriter _stealActionsSingleItemWriter;
    private readonly StealActionsItemStackWriter _stealActionsItemStackWriter;
    private readonly StealActionsMultipleItemWriter _stealActionsMultipleItemWriter;

    public StealingScreen(World world, GameSession session) : base("", new ScreenSurface(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2))
    {
        _world = world;
        _session = session;
        UseMouse = false;
        _selectedItems = new List<Item>();
        _stealingListScreen = new StealingListScreen(RootScreen.ScreenSize.X - 62, 41, session.Hero);

        _stealActionsSingleItemWriter = new StealActionsSingleItemWriter();
        _stealActionsItemStackWriter = new StealActionsItemStackWriter();
        _stealActionsMultipleItemWriter = new StealActionsMultipleItemWriter();

        List<ElementDetailsWriter<Item>> itemWriters = new List<ElementDetailsWriter<Item>>()
        {
            new CommonItemPropertiesWriter(),
            new EquipmentItemDetailsWriter(),
            new MeleeItemDetailsWriter(),
            new UsableItemDetailsWriter(),
            new ArmorItemDetailsWriter(),
            _stealActionsSingleItemWriter
        };

        List<MultiSelectionDetailsWriter<ItemStack, Item>> multiSelectionWriters = new List<MultiSelectionDetailsWriter<ItemStack, Item>>()
        {
            new DefaultMultipleItemWriter(),
            _stealActionsMultipleItemWriter
        };

        List<ElementDetailsWriter<ItemStack>> parentWriters = new List<ElementDetailsWriter<ItemStack>>()
        {
            new DefaultItemStackWriter(),
            _stealActionsItemStackWriter
        };

        _itemDetailsScreen = new ListDetailsScreen<ItemStack, Item>(49, 41, parentWriters, itemWriters, multiSelectionWriters, new InventoryNullDetailsWriter(), session.Hero, world);
        _itemDetailsScreen.Position = new Point(_stealingListScreen.Width + 1, 0);

        _stealingListScreen.OnSelectedRowsUpdated += OnSelectedItemsUpdated;

        ContainedScreen.Children.Add(_itemDetailsScreen);
        ContainedScreen.Children.Add(_stealingListScreen);
    }

    public void SetTarget(Stealable target)
    {
        _target = target;
        _stealingListScreen.SetActors(_session.Hero, target);
        _stealActionsSingleItemWriter.SetActors(_session.Hero, target);
        _stealActionsItemStackWriter.SetActors(_session.Hero, target);
        _stealActionsMultipleItemWriter.SetActors(_session.Hero, target);
        _itemDetailsScreen.PrintNullSelection();
    }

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

    private void Close()
    {
        OnCloseSignal.Invoke();
    }
    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.Escape))
        {
            Close();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.W) || keyboard.IsKeyPressed(Keys.Up))
        {
            _stealingListScreen.ScrollUp();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.S) || keyboard.IsKeyPressed(Keys.Down))
        {
            _stealingListScreen.ScrollDown();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.T)) //Grab
        {
            if (_selectedItems.Count > 0)
            {
                _session.SubmitAction(new StealItemsAction(_selectedItems, _target));
                Close();
                return true;
            }
        }

        return false;
    }
}