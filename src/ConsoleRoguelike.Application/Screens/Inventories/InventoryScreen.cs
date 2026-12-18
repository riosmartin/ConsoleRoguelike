using ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Footers;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Inventories;

public class InventoryScreen : MarginContainer, TopLevelScreen
{
    public delegate void OnUseItemOnSelfSignalEvent(UsableOnSelfItem item);
    public delegate void OnUseItemOnTileSignalEvent(UsableOnTileItem item);
    public delegate void OnCloseSignalEvent();

    public event OnUseItemOnTileSignalEvent OnUseItemOnTileSignal;
    public event OnUseItemOnSelfSignalEvent OnUseItemOnSelfSignal;
    public event OnCloseSignalEvent OnCloseSignal;

    private readonly World _world;
    private readonly GameSession _session;
    private readonly InventoryListScreen _inventoryListScreen;
    private readonly ListDetailsScreen<ItemStack, Item> _itemDetailsScreen;
    private Humanoid _owner;
    private List<Item> _selectedItems = new List<Item>();
    public InventoryScreen(World world, GameSession session) : base("", new ScreenSurface(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2))
    {
        _world = world;
        _session = session;
        UseMouse = false;
        _inventoryListScreen = new InventoryListScreen(RootScreen.ScreenSize.X - 62, 41, new InventoryFooter(session.Hero), session.Hero);

        List<ElementDetailsWriter<Item>> itemWriters = new List<ElementDetailsWriter<Item>>()
        {
            new CommonItemPropertiesWriter(),
            new EquipmentItemDetailsWriter(),
            new MeleeItemDetailsWriter(),
            new RangedItemDetailsWriter(),
            new UsableItemDetailsWriter(),
            new ArmorItemDetailsWriter(),
            new UsedInRecipesWriter(),
            new InventoryActionsSingleItemWriter(session.Hero)
        };

        List<ElementDetailsWriter<ItemStack>> parentWriters = new List<ElementDetailsWriter<ItemStack>>()
        {
            new DefaultItemStackWriter(),
            new UsedInRecipesWriter(),
            new InventoryActionsItemStackWriter()
        };

        List<MultiSelectionDetailsWriter<ItemStack, Item>> multiSelectionWriters = new List<MultiSelectionDetailsWriter<ItemStack, Item>>()
        {
            new DefaultMultipleItemWriter(),
            new InventoryActionsMultipleItemWriter()
        };

        _itemDetailsScreen = new ListDetailsScreen<ItemStack, Item>(49, 41, parentWriters, itemWriters, multiSelectionWriters, new InventoryNullDetailsWriter(), session.Hero, world);
        _itemDetailsScreen.Position = new Point(_inventoryListScreen.Width + 1, 0);

        _inventoryListScreen.OnSelectedRowsUpdated += OnSelectedItemsUpdated;

        ContainedScreen.Children.Add(_itemDetailsScreen);
        ContainedScreen.Children.Add(_inventoryListScreen);
    }

    public void SetOwner(Humanoid owner)
    {
        _owner = owner;
        _inventoryListScreen.SetItems(owner.GetItems());
    }

    public void RefreshItems()
    {
        _inventoryListScreen.SetItems(_owner.GetItems(), keepView: true);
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
        if (keyboard.IsKeyPressed(Keys.Escape) || keyboard.IsKeyPressed(Keys.I))
        {
            Close();
            return true;
        }
        else if (_inventoryListScreen.ProcessNavigation(keyboard))
        {
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.G)) //Drop
        {
            if (_selectedItems.Count > 0)
            {
                _session.SubmitAction(new DropItemsAction(_selectedItems));
                Close();
                return true;
            }
        }
        else if (keyboard.IsKeyPressed(Keys.E)) //Equip
        {
            if (_selectedItems.Count == 1 && _selectedItems.First() is Equipment equipment)
            {
                //E is for the first slot and Shift+E for the second. The key of another slot moves what is equipped.
                int slot = keyboard.IsKeyDown(Keys.LeftShift) || keyboard.IsKeyDown(Keys.RightShift) ? 1 : 0;
                if (slot >= equipment.BodyParts.Length)
                    return false;

                BodyPart bodyPart = equipment.BodyParts[slot];
                if (_owner.LocateEquipment(equipment) == bodyPart)
                    _session.SubmitAction(new UnequipItemAction(bodyPart));
                else
                    _session.SubmitAction(new EquipItemAction(_selectedItems.First(), bodyPart));

                Close();
                return true;
            }
        }
        else if (keyboard.IsKeyPressed(Keys.F)) //Use
        {
            if (_selectedItems.Count == 1)
            {
                Item item = _selectedItems.First();

                if (item is UsableOnSelfItem usableOnSelfItem)
                {
                    _session.SubmitAction(new UseItemOnSelfAction(usableOnSelfItem));
                    Close();
                    return true;
                } 
                else if (item is UsableOnTileItem usableOnTileItem)
                {
                    OnUseItemOnTileSignal.Invoke(usableOnTileItem);
                    return true;
                }
            }
        }

        return false;
    }
}
