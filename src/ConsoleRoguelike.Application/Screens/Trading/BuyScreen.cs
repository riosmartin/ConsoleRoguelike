using ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Trades;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class BuyScreen : MarginContainer, TopLevelScreen
{
    public delegate void OnCloseSignalEvent();
    public event OnCloseSignalEvent OnCloseSignal;
    private readonly RootScreen _rootScreen;
    private readonly World _world;
    private readonly BuyListScreen _buyListScreen;
    private readonly ListDetailsScreen<ItemStack, Item> _itemDetailsScreen;
    private readonly TradeModeScreen _tradeModeScreen;
    private readonly BuyPriceColumn _buyPriceColumn;
    private readonly BuyPriceSingleItemDetailsWriter _buyPriceSingleItemDetailsWriter;
    private readonly BuyPriceItemStackDetailsWriter _buyPriceItemStackDetailsWriter;
    private readonly BuyPriceMultipleItemDetailsWriter _buyPriceMultipleItemDetailsWriter;
    private readonly BuyActionsSingleItemWriter _buyActionsSingleItemWriter;
    private readonly BuyActionsItemStackWriter _buyActionsItemStackWriter;
    private readonly BuyActionsMultipleItemWriter _buyActionsMultipleItemWriter;
    private readonly TradeFooter _footer;
    private Trader _seller;

    public Trader Seller => _seller;
    private List<Item> _selectedItems = new List<Item>();


    public BuyScreen(World world, RootScreen rootScreen) : base("", new ScreenSurface(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2))
    {
        _world = world;
        _rootScreen = rootScreen;
        UseMouse = true;
        ContainedScreen.UseMouse = true;

        _buyPriceColumn = new BuyPriceColumn(10, rootScreen.Session.Hero);
        _buyPriceSingleItemDetailsWriter = new BuyPriceSingleItemDetailsWriter(rootScreen.Session.Hero);
        _buyPriceItemStackDetailsWriter = new BuyPriceItemStackDetailsWriter(rootScreen.Session.Hero);
        _buyPriceMultipleItemDetailsWriter = new BuyPriceMultipleItemDetailsWriter(rootScreen.Session.Hero);
        _buyActionsSingleItemWriter = new BuyActionsSingleItemWriter(rootScreen.Session.Hero);
        _buyActionsItemStackWriter = new BuyActionsItemStackWriter(rootScreen.Session.Hero);
        _buyActionsMultipleItemWriter = new BuyActionsMultipleItemWriter(rootScreen.Session.Hero);
        _footer = new TradeFooter(rootScreen.Session.Hero);

        _buyListScreen = new BuyListScreen(RootScreen.ScreenSize.X - 62, 41, rootScreen.Session.Hero, _footer);

        List<ElementDetailsWriter<Item>> itemWriters = new List<ElementDetailsWriter<Item>>()
        {
            new CommonItemPropertiesWriter(),
            new EquipmentItemDetailsWriter(),
            new MeleeItemDetailsWriter(),
            new UsableItemDetailsWriter(),
            new ArmorItemDetailsWriter(),
            _buyPriceSingleItemDetailsWriter,
            _buyActionsSingleItemWriter
        };
        List<ElementDetailsWriter<ItemStack>> parentWriters = new List<ElementDetailsWriter<ItemStack>>()
        {
            new DefaultItemStackWriter(),
            _buyPriceItemStackDetailsWriter,
            _buyActionsItemStackWriter
        };

        List<MultiSelectionDetailsWriter<ItemStack, Item>> multiSelectionWriters = new List<MultiSelectionDetailsWriter<ItemStack, Item>>()
        {
            new DefaultMultipleItemWriter(),
            _buyPriceMultipleItemDetailsWriter,
            _buyActionsMultipleItemWriter
        };

        _itemDetailsScreen = new ListDetailsScreen<ItemStack, Item>(49, 36, parentWriters, itemWriters, multiSelectionWriters, new InventoryNullDetailsWriter(), rootScreen.Session.Hero, world);
        _itemDetailsScreen.Position = new Point(_buyListScreen.Width + 1, 0);

        _tradeModeScreen = new TradeModeScreen(true);
        _tradeModeScreen.OnSwitchSignal += OnSwitchTradeModeButtonClicked;
        _tradeModeScreen.Position = (_itemDetailsScreen.Position.X, _itemDetailsScreen.Height);

        _buyListScreen.OnSelectedRowsUpdated += OnSelectedItemsUpdated;

        ContainedScreen.Children.Add(_itemDetailsScreen);
        ContainedScreen.Children.Add(_buyListScreen);
        ContainedScreen.Children.Add(_tradeModeScreen);

    }

    private void OnSwitchTradeModeButtonClicked()
    {
        _rootScreen.OpenSellScreen(_seller);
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

    public void SetSeller(Trader seller)
    {
        _seller = seller;

        _buyPriceColumn.SetSeller(seller);
        _buyPriceSingleItemDetailsWriter.SetSeller(seller);
        _buyPriceMultipleItemDetailsWriter.SetSeller(seller);
        _buyActionsSingleItemWriter.SetSeller(seller);
        _buyActionsItemStackWriter.SetSeller(seller);
        _buyActionsMultipleItemWriter.SetSeller(seller);
        _footer.SetTrader(seller);

        _buyListScreen.SetSeller(seller);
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
            _buyListScreen.ScrollUp();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.S) || keyboard.IsKeyPressed(Keys.Down))
        {
            _buyListScreen.ScrollDown();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.B))
        {
            
            if (_selectedItems.Sum(x => BuyItemsAction.CalculateBuyPrice(x, _rootScreen.Session.Hero, _seller)) > _rootScreen.Session.Hero.Gold)
                return true;

            if (_selectedItems.Count > 0)
            {
                _rootScreen.Session.SubmitAction(new BuyItemsAction(_selectedItems, _seller));
                Close();
                return true;
            }
        }
        else if (keyboard.IsKeyPressed(Keys.Q))
        {
            _rootScreen.OpenSellScreen(_seller);
        }

        return false;
    }
}