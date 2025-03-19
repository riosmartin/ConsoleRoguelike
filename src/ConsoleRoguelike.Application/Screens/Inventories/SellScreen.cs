using ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Footers;
using ConsoleRoguelike.GameRules;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Inventories;

public class SellScreen : MarginContainer, TopLevelScreen
{
    public delegate void OnCloseSignalEvent();
    public event OnCloseSignalEvent OnCloseSignal;
    private readonly RootScreen _rootScreen;
    private readonly GameState _gameState;
    private readonly ItemListScreen _itemListScreen;
    private readonly ItemDetailsScreen _itemDetailsScreen;
    private readonly TradeModeScreen _tradeModeScreen;
    private readonly SellPriceColumn _sellPriceColumn;
    private readonly SellPriceSingleItemDetailsWriter _sellPriceSingleItemDetailsWriter;
    private readonly SellPriceMultipleItemDetailsWriter _sellPriceMultipleItemDetailsWriter;
    private readonly SellActionsSingleItemWriter _sellActionsSingleItemWriter;
    private readonly SellActionsMultipleItemWriter _sellActionsMultipleItemWriter;
    private readonly TradeFooter _footer;
    private readonly TradingCalculator _tradingCalculator;
    private TradeStand _tradeStand;
    
    public SellScreen(GameState gameState, RootScreen rootScreen) : base("", new ScreenSurface(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2))
    {
        _gameState = gameState;
        _rootScreen = rootScreen;
        UseMouse = true;
        ContainedScreen.UseMouse = true;
        _tradingCalculator = new TradingCalculator();
        
        _sellPriceColumn = new SellPriceColumn(10, gameState.Hero);
        _sellPriceSingleItemDetailsWriter = new SellPriceSingleItemDetailsWriter(gameState.Hero);
        _sellPriceMultipleItemDetailsWriter = new SellPriceMultipleItemDetailsWriter(gameState.Hero);
        _sellActionsSingleItemWriter = new SellActionsSingleItemWriter(gameState.Hero);
        _sellActionsMultipleItemWriter = new SellActionsMultipleItemWriter(gameState.Hero);
        _footer = new TradeFooter(gameState.Hero);

        List<ItemListColumn> listColumns = new List<ItemListColumn>()
        {
            new DefaultItemNameColumn(53),
            new WeightColumn(10),
            new ConditionColumn(10),
            new ValueColumn(10),
            _sellPriceColumn
        };

        _itemListScreen = new ItemListScreen("SELL", RootScreen.ScreenSize.X - 62, 41, listColumns, _footer);
        List<SingleItemDetailsWriter> singleItemDetailsWriters = new List<SingleItemDetailsWriter>()
        {
            new CommonItemPropertiesWriter(),
            new EquipmentItemDetailsWriter(),
            new MeleeItemDetailsWriter(),
            new ArmorItemDetailsWriter(),
            _sellPriceSingleItemDetailsWriter,
            _sellActionsSingleItemWriter
        };

        List<MultipleItemDetailsWriter> multipleItemDetailsWriters = new List<MultipleItemDetailsWriter>()
        {
            new DefaultMultipleItemWriter(),
            _sellPriceMultipleItemDetailsWriter,
            _sellActionsMultipleItemWriter
        };

        _itemDetailsScreen = new ItemDetailsScreen(singleItemDetailsWriters, multipleItemDetailsWriters, 49, 36);
        _itemDetailsScreen.Position = new Point(_itemListScreen.Width + 1, 0);

        _tradeModeScreen = new TradeModeScreen(false);
        _tradeModeScreen.OnSwitchSignal += OnSwitchTradeModeButtonClicked;
        _tradeModeScreen.Position = (_itemDetailsScreen.Position.X, _itemDetailsScreen.Height);

        _itemListScreen.OnSelectedRowsUpdated += OnItemRowsSelected;

        ContainedScreen.Children.Add(_itemDetailsScreen);
        ContainedScreen.Children.Add(_itemListScreen);
        ContainedScreen.Children.Add(_tradeModeScreen);
    }

    private void OnSwitchTradeModeButtonClicked()
    {
        _rootScreen.OpenBuyScreen(_tradeStand);
    }

    public void SetTradeStand(TradeStand tradeStand)
    {
        _tradeStand = tradeStand;

        _sellPriceColumn.SetBuyer(tradeStand.Owner);
        _sellPriceSingleItemDetailsWriter.SetBuyer(tradeStand.Owner);
        _sellPriceMultipleItemDetailsWriter.SetBuyer(tradeStand.Owner);
        _sellActionsSingleItemWriter.SetBuyer(tradeStand.Owner);
        _sellActionsMultipleItemWriter.SetBuyer(tradeStand.Owner);
        _footer.SetSeller(tradeStand.Owner);

        _itemListScreen.SetItems(_gameState.Hero.Inventory.Items);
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
        if (keyboard.IsKeyPressed(Keys.Escape))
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
        else if (keyboard.IsKeyPressed(Keys.B))
        {
            List<Item> selectedItems = _itemListScreen.GetSelectedItems();

            if (selectedItems.Sum(x => _tradingCalculator.CalculateSellPrice(x, _tradeStand.Owner, _gameState.Hero)) > _tradeStand.Owner.Gold)
                return true;

            if (selectedItems.Count > 0)
            {
                _gameState.Hero.SetNextAction(new SellItemsAction(selectedItems, _tradeStand));
                Close();
                return true;
            }
        } 
        else if (keyboard.IsKeyPressed(Keys.Q))
        {
            _rootScreen.OpenBuyScreen(_tradeStand);
        }

        return false;
    }
}