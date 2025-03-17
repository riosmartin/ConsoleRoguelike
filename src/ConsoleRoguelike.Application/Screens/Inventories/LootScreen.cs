using ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;
using ConsoleRoguelike.GameRules;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Inventories;

public class LootScreen : ScreenSurface
{
    public delegate void OnCloseSignalEvent();
    public event OnCloseSignalEvent OnCloseSignal;

    private readonly GameState _gameState;
    private readonly ItemListScreen _itemListScreen;
    private readonly ItemDetailsScreen _itemDetailsScreen;
    
    private Point _tilePosition;

    public LootScreen(GameState gameState) : base(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2)
    {
        _gameState = gameState;
        UseMouse = false;

        List<ItemListColumn> listColumns = new List<ItemListColumn>()
        {
            new DefaultItemNameColumn(64),
            new WeightColumn(10),
            new ConditionColumn(10),
            new ValueColumn(10)
        };

        _itemListScreen = new ItemListScreen(RootScreen.ScreenSize.X - 62, 41, listColumns);
        MarginContainer itemListContainer = new MarginContainer("LOOT", _itemListScreen);

        List<SingleItemDetailsWriter> singleItemDetailsWriters = new List<SingleItemDetailsWriter>()
        {
            new CommonItemPropertiesWriter(),
            new EquipmentItemDetailsWriter(),
            new MeleeItemDetailsWriter(),
            new ArmorItemDetailsWriter(),
            new LootActionsSingleItemWriter(gameState.Hero)
        };

        List<MultipleItemDetailsWriter> multipleItemDetailsWriters = new List<MultipleItemDetailsWriter>()
        {
            new DefaultMultipleItemWriter(),
            new LootActionsMultipleItemWriter()
        };

        _itemDetailsScreen = new ItemDetailsScreen(singleItemDetailsWriters, multipleItemDetailsWriters);
        _itemDetailsScreen.Position = new Point(itemListContainer.Width, 0);

        _itemListScreen.OnSelectedRowsUpdated += OnItemRowsSelected;

        Children.Add(_itemDetailsScreen);
        Children.Add(itemListContainer);
    }

    public void SetTilePosition(Point position)
    {
        _tilePosition = position;
        _itemListScreen.SetItems(_gameState.CurrentMap.GetItemContainerAt(position).Items);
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
        else if (keyboard.IsKeyPressed(Keys.G)) //Grab
        {
            List<Item> selectedItems = _itemListScreen.GetSelectedItems();

            if (selectedItems.Count > 0)
            {
                _gameState.Hero.SetNextAction(new LootItemsFromTileAction(selectedItems, _tilePosition));
                Close();
                return true;
            }

        }

        return false;
    }
}