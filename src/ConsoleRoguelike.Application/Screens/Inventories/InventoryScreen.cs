using ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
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
    private readonly World _world;
    private readonly InventoryListScreen _inventoryListScreen;
    private readonly ListDetailsScreen<ItemStack, Item> _itemDetailsScreen;
    private Humanoid _owner;
    public delegate void OnCloseSignalEvent();
    public event OnCloseSignalEvent OnCloseSignal;
    private List<Item> _selectedItems = new List<Item>();
    public InventoryScreen(World world) : base("", new ScreenSurface(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2))
    {
        _world = world;
        UseMouse = false;

        _inventoryListScreen = new InventoryListScreen(RootScreen.ScreenSize.X - 62, 41, world.Hero);

        List<ElementDetailsWriter<Item>> itemWriters = new List<ElementDetailsWriter<Item>>()
        {
            new CommonItemPropertiesWriter(),
            new EquipmentItemDetailsWriter(),
            new MeleeItemDetailsWriter(),
            new ArmorItemDetailsWriter(),
            new InventoryActionsSingleItemWriter(world.Hero)
        };

        List<ElementDetailsWriter<ItemStack>> parentWriters = new List<ElementDetailsWriter<ItemStack>>()
        {
            new DefaultItemStackWriter(),
            new InventoryActionsItemStackWriter()
        };

        List<MultiSelectionDetailsWriter<ItemStack, Item>> multiSelectionWriters = new List<MultiSelectionDetailsWriter<ItemStack, Item>>()
        {
            new DefaultMultipleItemWriter(),
            new InventoryActionsMultipleItemWriter()
        };

        _itemDetailsScreen = new ListDetailsScreen<ItemStack, Item>(49, 41, parentWriters, itemWriters, multiSelectionWriters, new InventoryNullDetailsWriter());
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

    public void OnSelectedItemsUpdated(List<ItemStack> selectedItemStacks, List<Item> selectedItems)
    {
        if (selectedItemStacks.Count == 0 && selectedItems.Count == 0)
            _itemDetailsScreen.PrintNullSelection();
        else if (selectedItemStacks.Count == 0 && selectedItems.Count == 1)
            _itemDetailsScreen.PrintChild(selectedItems.First());
        else if (selectedItemStacks.Count == 1 && selectedItems.Count == 0)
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
        else if (keyboard.IsKeyPressed(Keys.G)) //Drop
        {
            if (_selectedItems.Count > 0)
            {
                _world.Hero.SetNextAction(new DropItemsAction(_selectedItems));
                Close();
                return true;
            }
        }
        else if (keyboard.IsKeyPressed(Keys.E)) //Equip
        {
            if (_selectedItems.Count == 1 && _selectedItems.First() is Equipment equipment)
            {
                BodyPart? equippedBodyPart = _owner.LocateEquipment(equipment);
                if (equippedBodyPart is not null)
                {
                    _world.Hero.SetNextAction(new UnequipItemAction(equippedBodyPart.Value));
                    Close();
                    return true;
                } 
                
                _world.Hero.SetNextAction(new EquipItemAction(_selectedItems.First(), equipment.BodyParts.First()));
                Close();
                return true;
            }
        }

        return false;
    }
}