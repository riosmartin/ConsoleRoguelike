using ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Footers;
using ConsoleRoguelike.GameRules;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Inventories;

public class InventoryScreen : ScreenSurface
{
    private readonly GameState _gameState;
    private readonly ItemListScreen _itemListScreen;
    private readonly ItemDetailsScreen _itemDetailsScreen;
    private Humanoid _owner;
    public delegate void OnCloseSignalEvent();
    public event OnCloseSignalEvent OnCloseSignal;

    public InventoryScreen(GameState gameState) : base(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2)
    {
        _gameState = gameState;
        UseMouse = false;

        List<ItemListColumn> listColumns = new List<ItemListColumn>()
        {
            new InventoryItemNameColumn(64, gameState.Hero),
            new WeightColumn(10),
            new ConditionColumn(10),
            new ValueColumn(10)
        };

        _itemListScreen = new ItemListScreen(RootScreen.ScreenSize.X - 62, 41, listColumns, new InventoryFooter(gameState.Hero));
        MarginContainer itemListContainer = new MarginContainer("INVENTORY", _itemListScreen);

        List<SingleItemDetailsWriter> singleItemDetailsWriters = new List<SingleItemDetailsWriter>()
        {
            new CommonItemPropertiesWriter(),
            new EquipmentItemDetailsWriter(),
            new MeleeItemDetailsWriter(),
            new ArmorItemDetailsWriter(),
            new InventoryActionsSingleItemWriter(gameState.Hero)
        };

        List<MultipleItemDetailsWriter> multipleItemDetailsWriters = new List<MultipleItemDetailsWriter>()
        {
            new DefaultMultipleItemWriter(),
            new InventoryActionsMultipleItemWriter()
        };

        _itemDetailsScreen = new ItemDetailsScreen(singleItemDetailsWriters, multipleItemDetailsWriters);
        _itemDetailsScreen.Position = new Point(itemListContainer.Width, 0);

        _itemListScreen.OnSelectedRowsUpdated += OnItemRowsSelected;

        Children.Add(_itemDetailsScreen);
        Children.Add(itemListContainer);
    }

    public void SetOwner(Humanoid owner)
    {
        _owner = owner;
        _itemListScreen.SetItems(owner.Inventory.Items);
    }

    public void OnItemRowsSelected(List<ItemStack> selectedItemStacks)
    {
        _itemDetailsScreen.UpdateView(selectedItemStacks);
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
            _itemListScreen.SelectPreviousItem();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.S) || keyboard.IsKeyPressed(Keys.Down))
        {
            _itemListScreen.SelectNextItem();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.Q)) //Drop
        {
            List<Item> selectedItems = _itemListScreen.GetSelectedItems();

            if (selectedItems.Count > 0)
            {
                _gameState.Hero.SetNextAction(new DropItemsAction(selectedItems));
                Close();
                return true;
            }
                
        }
        else if (keyboard.IsKeyPressed(Keys.E)) //Equip
        {
            
            List<Item> selectedItems = _itemListScreen.GetSelectedItems();
            if (selectedItems.Count == 1 && selectedItems.First() is Equipment equipment)
            {
                BodyPart? equippedBodyPart = _owner.LocateEquipment(equipment);
                if (equippedBodyPart is not null)
                {
                    _gameState.Hero.SetNextAction(new UnequipItemAction(equippedBodyPart.Value));
                    Close();
                    return true;
                } 
                
                _gameState.Hero.SetNextAction(new EquipItemAction(selectedItems.First(), equipment.BodyParts.First()));
                Close();
                return true;
            }
        }

        return false;
    }
}