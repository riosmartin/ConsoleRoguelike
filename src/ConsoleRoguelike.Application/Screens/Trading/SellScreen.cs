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

public class SellScreen : MarginContainer, TopLevelScreen
{
    public delegate void OnCloseSignalEvent();
    public event OnCloseSignalEvent OnCloseSignal;
    private readonly RootScreen _rootScreen;
    private readonly World _world;
    private readonly SellListScreen _sellListScreen;
    private readonly ListDetailsScreen<ItemStack, Item> _itemDetailsScreen;
    private readonly TradeModeScreen _tradeModeScreen;
    private readonly SellPriceSingleItemDetailsWriter _sellPriceSingleItemDetailsWriter;
    private readonly SellPriceMultipleItemDetailsWriter _sellPriceMultipleItemDetailsWriter;
    private readonly SellPriceItemStackDetailsWriter _sellPriceItemStackDetailsWriter;
    private readonly SellActionsSingleItemWriter _sellActionsSingleItemWriter;
    private readonly SellActionsItemStackWriter _sellActionsItemStackWriter;
    private readonly SellActionsMultipleItemWriter _sellActionsMultipleItemWriter;
    private readonly TradeFooter _footer;
    private Trader _buyer;

    public Trader Buyer => _buyer;
    private List<Item> _selectedItems = new List<Item>();

    public SellScreen(World world, RootScreen rootScreen) : base("", new ScreenSurface(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2))
    {
        _world = world;
        _rootScreen = rootScreen;
        UseMouse = true;
        ContainedScreen.UseMouse = true;

        _sellPriceSingleItemDetailsWriter = new SellPriceSingleItemDetailsWriter(rootScreen.Session.Hero);
        _sellPriceMultipleItemDetailsWriter = new SellPriceMultipleItemDetailsWriter(rootScreen.Session.Hero);
        _sellPriceItemStackDetailsWriter = new SellPriceItemStackDetailsWriter(rootScreen.Session.Hero);
        _sellActionsSingleItemWriter = new SellActionsSingleItemWriter(rootScreen.Session.Hero);
        _sellActionsItemStackWriter = new SellActionsItemStackWriter(rootScreen.Session.Hero);
        _sellActionsMultipleItemWriter = new SellActionsMultipleItemWriter(rootScreen.Session.Hero);
        _footer = new TradeFooter(rootScreen.Session.Hero);

        _sellListScreen = new SellListScreen(RootScreen.ScreenSize.X - 62, 41, rootScreen.Session.Hero, _footer);
        List<ElementDetailsWriter<Item>> itemWriters = new List<ElementDetailsWriter<Item>>()
        {
            new CommonItemPropertiesWriter(),
            new EquipmentItemDetailsWriter(),
            new MeleeItemDetailsWriter(),
            new RangedItemDetailsWriter(),
            new UsableItemDetailsWriter(),
            new ArmorItemDetailsWriter(),
            _sellPriceSingleItemDetailsWriter,
            _sellActionsSingleItemWriter
        };

        List<ElementDetailsWriter<ItemStack>> parentWriters = new List<ElementDetailsWriter<ItemStack>>()
        {
            new DefaultItemStackWriter(),
            _sellPriceItemStackDetailsWriter,
            _sellActionsItemStackWriter
        };

        List<MultiSelectionDetailsWriter<ItemStack, Item>> multiSelectionWriters = new List<MultiSelectionDetailsWriter<ItemStack, Item>>()
        {
            new DefaultMultipleItemWriter(),
            _sellPriceMultipleItemDetailsWriter,
            _sellActionsMultipleItemWriter
        };

        _itemDetailsScreen = new ListDetailsScreen<ItemStack, Item>(49, 36, parentWriters, itemWriters, multiSelectionWriters, new InventoryNullDetailsWriter(), rootScreen.Session.Hero, world);
        _itemDetailsScreen.Position = new Point(_sellListScreen.Width + 1, 0);

        _tradeModeScreen = new TradeModeScreen(false);
        _tradeModeScreen.OnSwitchSignal += OnSwitchTradeModeButtonClicked;
        _tradeModeScreen.Position = (_itemDetailsScreen.Position.X, _itemDetailsScreen.Height);

        _sellListScreen.OnSelectedRowsUpdated += OnSelectedItemsUpdated;

        ContainedScreen.Children.Add(_itemDetailsScreen);
        ContainedScreen.Children.Add(_sellListScreen);
        ContainedScreen.Children.Add(_tradeModeScreen);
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

    private void OnSwitchTradeModeButtonClicked()
    {
        _rootScreen.OpenBuyScreen(_buyer);
    }

    public void SetBuyer(Trader buyer)
    {
        _buyer = buyer;

        _sellPriceSingleItemDetailsWriter.SetBuyer(buyer);
        _sellPriceItemStackDetailsWriter.SetBuyer(buyer);
        _sellPriceMultipleItemDetailsWriter.SetBuyer(buyer);
        _sellActionsSingleItemWriter.SetBuyer(buyer);
        _sellActionsItemStackWriter.SetBuyer(buyer);
        _sellActionsMultipleItemWriter.SetBuyer(buyer);
        _footer.SetTrader(_buyer);

        _sellListScreen.SetBuyer(buyer);
        _sellListScreen.SetItems(GetItemsTheBuyerTrades());
    }

    public void RefreshStock()
    {
        _sellListScreen.SetItems(GetItemsTheBuyerTrades(), keepView: true);
    }

    private List<Item> GetItemsTheBuyerTrades()
    {
        return _rootScreen.Session.Hero.GetItems().Where(_buyer.Buys).ToList();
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
        else if (_sellListScreen.ProcessNavigation(keyboard))
        {
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.B))
        {
            if (_rootScreen.IsInputBlocked)
                return true;
            if (_selectedItems.Sum(x => SellItemsAction.CalculateSellPrice(x, _buyer, _rootScreen.Session.Hero)) > _buyer.Gold)
                return true;

            if (_selectedItems.Count > 0)
            {
                _rootScreen.Session.SubmitAction(new SellItemsAction(_selectedItems, _buyer));
                return true;
            }
        }
        else if (keyboard.IsKeyPressed(Keys.Q))
        {
            _rootScreen.OpenBuyScreen(_buyer);
            return true;
        }

        return false;
    }
}
