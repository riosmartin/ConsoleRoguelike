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

public class BuyScreen : MarginContainer, TopLevelScreen
{
    public delegate void OnCloseSignalEvent();
    public event OnCloseSignalEvent OnCloseSignal;
    private readonly RootScreen _rootScreen;
    private readonly GameState _gameState;
    private readonly ItemListScreen _itemListScreen;
    private readonly ItemDetailsScreen _itemDetailsScreen;
    private readonly TradeModeScreen _tradeModeScreen;
    private readonly BuyPriceColumn _buyPriceColumn;
    private readonly BuyPriceSingleItemDetailsWriter _buyPriceSingleItemDetailsWriter;
    private readonly BuyPriceMultipleItemDetailsWriter _buyPriceMultipleItemDetailsWriter;
    private readonly BuyActionsSingleItemWriter _buyActionsSingleItemWriter;
    private readonly BuyActionsMultipleItemWriter _buyActionsMultipleItemWriter;
    private readonly TradeFooter _footer;
    private readonly TradingCalculator _tradingCalculator;
    private TradeStand _tradeStand;
    
    public BuyScreen(GameState gameState, RootScreen rootScreen) : base("", new ScreenSurface(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2))
    {
        _gameState = gameState;
        _rootScreen = rootScreen;
        UseMouse = true;
        ContainedScreen.UseMouse = true;
        _tradingCalculator = new TradingCalculator();
        
        _buyPriceColumn = new BuyPriceColumn(10, gameState.Hero);
        _buyPriceSingleItemDetailsWriter = new BuyPriceSingleItemDetailsWriter(gameState.Hero);
        _buyPriceMultipleItemDetailsWriter = new BuyPriceMultipleItemDetailsWriter(gameState.Hero);
        _buyActionsSingleItemWriter = new BuyActionsSingleItemWriter(gameState.Hero);
        _buyActionsMultipleItemWriter = new BuyActionsMultipleItemWriter(gameState.Hero);
        _footer = new TradeFooter(gameState.Hero);

        List<ItemListColumn> listColumns = new List<ItemListColumn>()
        {
            new DefaultItemNameColumn(53),
            new WeightColumn(10),
            new ConditionColumn(10),
            new ValueColumn(10),
            _buyPriceColumn
        };

        _itemListScreen = new ItemListScreen("BUY", RootScreen.ScreenSize.X - 62, 41, listColumns, _footer);
        List<SingleItemDetailsWriter> singleItemDetailsWriters = new List<SingleItemDetailsWriter>()
        {
            new CommonItemPropertiesWriter(),
            new EquipmentItemDetailsWriter(),
            new MeleeItemDetailsWriter(),
            new ArmorItemDetailsWriter(),
            _buyPriceSingleItemDetailsWriter,
            _buyActionsSingleItemWriter
        };

        List<MultipleItemDetailsWriter> multipleItemDetailsWriters = new List<MultipleItemDetailsWriter>()
        {
            new DefaultMultipleItemWriter(),
            _buyPriceMultipleItemDetailsWriter,
            _buyActionsMultipleItemWriter
        };

        _itemDetailsScreen = new ItemDetailsScreen(singleItemDetailsWriters, multipleItemDetailsWriters, 49, 36);
        _itemDetailsScreen.Position = new Point(_itemListScreen.Width + 1, 0);

        _tradeModeScreen = new TradeModeScreen(true);
        _tradeModeScreen.OnSwitchSignal += OnSwitchTradeModeButtonClicked;
        _tradeModeScreen.Position = (_itemDetailsScreen.Position.X, _itemDetailsScreen.Height);

        _itemListScreen.OnSelectedRowsUpdated += OnItemRowsSelected;

        ContainedScreen.Children.Add(_itemDetailsScreen);
        ContainedScreen.Children.Add(_itemListScreen);
        ContainedScreen.Children.Add(_tradeModeScreen);
        
    }

    private void OnSwitchTradeModeButtonClicked()
    {
        _rootScreen.OpenSellScreen(_tradeStand);
    }

    public void SetTradeStand(TradeStand tradeStand)
    {
        _tradeStand = tradeStand;

        _buyPriceColumn.SetSeller(tradeStand.Owner);
        _buyPriceSingleItemDetailsWriter.SetSeller(tradeStand.Owner);
        _buyPriceMultipleItemDetailsWriter.SetSeller(tradeStand.Owner);
        _buyActionsSingleItemWriter.SetSeller(tradeStand.Owner);
        _buyActionsMultipleItemWriter.SetSeller(tradeStand.Owner);
        _footer.SetSeller(tradeStand.Owner);

        _itemListScreen.SetItems(tradeStand.GetWares());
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

            if (selectedItems.Sum(x => _tradingCalculator.CalculateBuyPrice(x, _gameState.Hero, _tradeStand.Owner)) > _gameState.Hero.Gold)
                return true;

            if (selectedItems.Count > 0)
            {
                _gameState.Hero.SetNextAction(new BuyItemsAction(selectedItems, _tradeStand));
                Close();
                return true;
            }
        }
        else if (keyboard.IsKeyPressed(Keys.Q))
        {
            _rootScreen.OpenSellScreen(_tradeStand);
        }

        return false;
    }
}