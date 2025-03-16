using ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;
using ConsoleRoguelike.GameRules;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Inventories;

public class LootScreen : ScreenSurface
{
    private readonly GameState _gameState;
    private readonly ItemListScreen _itemListScreen;
    private readonly ItemDetailsScreen _itemDetailsScreen;
    public delegate void OnCloseSignalEvent();
    public event OnCloseSignalEvent OnCloseSignal;

    public LootScreen(GameState gameState) : base(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2)
    {
        _gameState = gameState;
        UseMouse = false;

        List<ItemListColumn> listColumns = new List<ItemListColumn>()
        {
            new DefaultItemNameColumn(196),
            new WeightColumn(10),
            new ConditionColumn(10)
        };

        _itemListScreen = new ItemListScreen(RootScreen.ScreenSize.X - 62, 41, listColumns);
        MarginContainer itemListContainer = new MarginContainer("LOOT", _itemListScreen);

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
        //_owner = owner;
        _itemListScreen.SetOwner(owner);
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
        return false;
    }
}