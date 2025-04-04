using ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemTarget.Items.ItemDetails;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemTarget.Items;

public class InventoryItemTargetScreen : MarginContainer, TopLevelScreen
{
    public delegate void OnUseOnItemSignalEvent(Item targetItem, UsableOnItemItem item);
    public delegate void OnCloseSignalEvent();

    public event OnUseOnItemSignalEvent OnUseOnItemSignal;
    public event OnCloseSignalEvent OnCloseSignal;

    private readonly World _world;
    private readonly InventoryListScreen _inventoryListScreen;
    private readonly ListDetailsScreen<ItemStack, Item> _itemDetailsScreen;
    private readonly UseItemOnItemFooter _footer;
    private Humanoid _owner;
    private UsableOnItemItem _item;
    private List<Item> _selectedItems = new List<Item>();
    public InventoryItemTargetScreen(World world) : base("", new ScreenSurface(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2))
    {
        _world = world;
        UseMouse = false;
        _footer = new UseItemOnItemFooter();
        _inventoryListScreen = new InventoryListScreen(RootScreen.ScreenSize.X - 62, 41, _footer, world.Hero);

        List<ElementDetailsWriter<Item>> itemWriters = new List<ElementDetailsWriter<Item>>()
        {
            new CommonItemPropertiesWriter(),
            new EquipmentItemDetailsWriter(),
            new MeleeItemDetailsWriter(),
            new ArmorItemDetailsWriter(),
            new UsableItemDetailsWriter(),
            new InventoryItemTargetItemWriter()
        };

        List<ElementDetailsWriter<ItemStack>> parentWriters = new List<ElementDetailsWriter<ItemStack>>()
        {
            new DefaultItemStackWriter(),
        };

        List<MultiSelectionDetailsWriter<ItemStack, Item>> multiSelectionWriters = new List<MultiSelectionDetailsWriter<ItemStack, Item>>()
        {
            new DefaultMultipleItemWriter(),
        };

        _itemDetailsScreen = new ListDetailsScreen<ItemStack, Item>(49, 41, parentWriters, itemWriters, multiSelectionWriters, new InventoryNullDetailsWriter(), world);
        _itemDetailsScreen.Position = new Point(_inventoryListScreen.Width + 1, 0);

        _inventoryListScreen.OnSelectedRowsUpdated += OnSelectedItemsUpdated;

        ContainedScreen.Children.Add(_itemDetailsScreen);
        ContainedScreen.Children.Add(_inventoryListScreen);
    }

    public void SetOwner(Humanoid owner, UsableOnItemItem item)
    {
        _owner = owner;
        _item = item;
        _footer.SetItem(_item);
        _inventoryListScreen.SetItems(owner.GetItems().Where(x => item.ValidateTargetItem(x)).ToList());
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

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.Escape) || keyboard.IsKeyPressed(Keys.I))
        {
            OnCloseSignal.Invoke();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.W) || keyboard.IsKeyPressed(Keys.Up))
        {
            _inventoryListScreen.SelectPreviousItem();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.S) || keyboard.IsKeyPressed(Keys.Down))
        {
            _inventoryListScreen.SelectNextItem();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.F))
        {
            if (_selectedItems.Count == 1)
            {
                OnUseOnItemSignal.Invoke(_selectedItems.First(), _item);
                return true;
            }
        }

        return false;
    }
}