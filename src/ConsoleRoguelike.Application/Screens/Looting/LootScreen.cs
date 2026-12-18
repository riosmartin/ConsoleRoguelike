using ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Looting;

public class LootScreen : MarginContainer, TopLevelScreen
{
    public delegate void OnCloseSignalEvent();
    public event OnCloseSignalEvent OnCloseSignal;

    private List<Item> _itemsToLoot;
    private readonly World _world;
    private readonly GameSession _session;
    private readonly LootingListScreen _lootingListScreen;
    private readonly ListDetailsScreen<ItemStack, Item> _itemDetailsScreen;
    private List<Item> _selectedItems = new List<Item>();
    private Point _tilePosition;
    private TileMap _map;

    public Point TilePosition => _tilePosition;
    public TileMap Map => _map;

    public LootScreen(World world, GameSession session) : base("", new ScreenSurface(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2))
    {
        _world = world;
        _session = session;
        UseMouse = false;

        _lootingListScreen = new LootingListScreen(RootScreen.ScreenSize.X - 62, 41, session.Hero);

        List<ElementDetailsWriter<Item>> itemWriters = new List<ElementDetailsWriter<Item>>()
        {
            new CommonItemPropertiesWriter(),
            new EquipmentItemDetailsWriter(),
            new MeleeItemDetailsWriter(),
            new RangedItemDetailsWriter(),
            new UsableItemDetailsWriter(),
            new ArmorItemDetailsWriter(),
            new LootActionsSingleItemWriter()
        };

        List<MultiSelectionDetailsWriter<ItemStack, Item>> multiSelectionWriters = new List<MultiSelectionDetailsWriter<ItemStack, Item>>()
        {
            new DefaultMultipleItemWriter(),
            new LootActionsMultipleItemWriter()
        };

        List<ElementDetailsWriter<ItemStack>> parentWriters = new List<ElementDetailsWriter<ItemStack>>()
        {
            new DefaultItemStackWriter(),
            new LootActionsItemStackWriter()
        };

        _itemDetailsScreen = new ListDetailsScreen<ItemStack, Item>(49, 41, parentWriters, itemWriters, multiSelectionWriters, new LootingNullDetailsWriter(), session.Hero, world);
        _itemDetailsScreen.Position = new Point(_lootingListScreen.Width + 1, 0);

        _lootingListScreen.OnSelectedRowsUpdated += OnSelectedItemsUpdated;

        ContainedScreen.Children.Add(_itemDetailsScreen);
        ContainedScreen.Children.Add(_lootingListScreen);
    }

    public void SetTilePosition(Point position)
    {
        _tilePosition = position;
        _map = _world.CurrentMap;
        _itemsToLoot = _world.CurrentMap.GetItemContainerAt(position).Items;
        _lootingListScreen.SetItems(_itemsToLoot);
        _itemDetailsScreen.PrintNullSelection();
    }

    public void RefreshItems()
    {
        _itemsToLoot = _map.GetItemContainerAt(_tilePosition).Items;
        _lootingListScreen.SetItems(_itemsToLoot, keepView: true);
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
        if (keyboard.IsKeyPressed(Keys.Escape))
        {
            Close();
            return true;
        }
        else if (_lootingListScreen.ProcessNavigation(keyboard))
        {
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.G)) //Grab
        {
            if (_selectedItems.Count > 0)
            {
                _session.SubmitAction(new LootItemsFromTileAction(_selectedItems, _tilePosition));
                Close();
                return true;
            }

            _session.SubmitAction(new LootItemsFromTileAction(new List<Item>(_itemsToLoot), _tilePosition));
            Close();
            return true;
        }

        return false;
    }
}
