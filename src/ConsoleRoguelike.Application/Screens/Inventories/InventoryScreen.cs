using ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Footers;
using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.GameRules;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Inventories;

public class InventoryScreen : MarginContainer, TopLevelScreen
{
    private readonly World _world;
    private readonly InventoryListScreen _inventoryListScreen;
    private readonly ItemDetailsScreen _itemDetailsScreen;
    private Humanoid _owner;
    public delegate void OnCloseSignalEvent();
    public event OnCloseSignalEvent OnCloseSignal;

    public InventoryScreen(World world) : base("", new ScreenSurface(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2))
    {
        _world = world;
        UseMouse = false;

        List<ListColumn<ItemStack, Item>> listColumns = new List<ListColumn<ItemStack, Item>>()
        {
            new InventoryItemNameColumn(64, world.Hero),
            new WeightColumn(10),
            new ConditionColumn(10),
            new ValueColumn(10)
        };

        _inventoryListScreen = new InventoryListScreen("INVENTORY", RootScreen.ScreenSize.X - 62, 41, listColumns, true, new InventoryFooter(world.Hero));

        List<SingleItemDetailsWriter> singleItemDetailsWriters = new List<SingleItemDetailsWriter>()
        {
            new CommonItemPropertiesWriter(),
            new EquipmentItemDetailsWriter(),
            new MeleeItemDetailsWriter(),
            new ArmorItemDetailsWriter(),
            new InventoryActionsSingleItemWriter(world.Hero)
        };

        List<MultipleItemDetailsWriter> multipleItemDetailsWriters = new List<MultipleItemDetailsWriter>()
        {
            new DefaultMultipleItemWriter(),
            new InventoryActionsMultipleItemWriter()
        };

        _itemDetailsScreen = new ItemDetailsScreen(singleItemDetailsWriters, multipleItemDetailsWriters);
        _itemDetailsScreen.Position = new Point(_inventoryListScreen.Width + 1, 0);

        _inventoryListScreen.OnSelectedItemsUpdated += OnSelectedItemsUpdated;

        ContainedScreen.Children.Add(_itemDetailsScreen);
        ContainedScreen.Children.Add(_inventoryListScreen);
    }

    public void SetOwner(Humanoid owner)
    {
        _owner = owner;
        _inventoryListScreen.SetItems(owner.GetItems());
    }

    public void OnSelectedItemsUpdated(List<Item> selectedItems)
    {
        _itemDetailsScreen.UpdateView(selectedItems);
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
        else if (keyboard.IsKeyPressed(Keys.Q)) //Drop
        {
            List<Item> selectedItems = _inventoryListScreen.GetSelectedItems();

            if (selectedItems.Count > 0)
            {
                _world.Hero.SetNextAction(new DropItemsAction(selectedItems));
                Close();
                return true;
            }
                
        }
        else if (keyboard.IsKeyPressed(Keys.E)) //Equip
        {
            
            List<Item> selectedItems = _inventoryListScreen.GetSelectedItems();
            if (selectedItems.Count == 1 && selectedItems.First() is Equipment equipment)
            {
                BodyPart? equippedBodyPart = _owner.LocateEquipment(equipment);
                if (equippedBodyPart is not null)
                {
                    _world.Hero.SetNextAction(new UnequipItemAction(equippedBodyPart.Value));
                    Close();
                    return true;
                } 
                
                _world.Hero.SetNextAction(new EquipItemAction(selectedItems.First(), equipment.BodyParts.First()));
                Close();
                return true;
            }
        }

        return false;
    }
}