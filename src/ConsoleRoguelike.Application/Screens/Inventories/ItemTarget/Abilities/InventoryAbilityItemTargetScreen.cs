using ConsoleRoguelike.Application.Screens.Inventories.ItemDetails;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists;
using ConsoleRoguelike.Application.Screens.Inventories.ItemTarget.Abilities.ItemDetails;
using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemTarget.Abilities;

public class InventoryAbilityItemTargetScreen : MarginContainer, TopLevelScreen
{
    public delegate void OnCastOnItemSignalEvent(Item item, ItemTargetAbility ability);
    public delegate void OnCloseSignalEvent();

    public event OnCastOnItemSignalEvent OnCastOnItemSignal;
    public event OnCloseSignalEvent OnCloseSignal;

    private readonly World _world;
    private readonly InventoryListScreen _inventoryListScreen;
    private readonly ListDetailsScreen<ItemStack, Item> _itemDetailsScreen;
    private readonly UseAbilityOnItemFooter _footer;
    private Humanoid _owner;
    private ItemTargetAbility _ability;
    private List<Item> _selectedItems = new List<Item>();
    public InventoryAbilityItemTargetScreen(World world) : base("", new ScreenSurface(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2))
    {
        _world = world;
        UseMouse = false;
        _footer = new UseAbilityOnItemFooter();
        _inventoryListScreen = new InventoryListScreen(RootScreen.ScreenSize.X - 62, 41, _footer, world.Hero);

        List<ElementDetailsWriter<Item>> itemWriters = new List<ElementDetailsWriter<Item>>()
        {
            new CommonItemPropertiesWriter(),
            new EquipmentItemDetailsWriter(),
            new MeleeItemDetailsWriter(),
            new ArmorItemDetailsWriter(),
            new UsableItemDetailsWriter(),
            new InventoryAbilityTargetItemWriter()
        };

        List<ElementDetailsWriter<ItemStack>> parentWriters = new List<ElementDetailsWriter<ItemStack>>()
        {
            new DefaultItemStackWriter(),
        };

        List<MultiSelectionDetailsWriter<ItemStack, Item>> multiSelectionWriters = new List<MultiSelectionDetailsWriter<ItemStack, Item>>()
        {
            new DefaultMultipleItemWriter(),
        };

        _itemDetailsScreen = new ListDetailsScreen<ItemStack, Item>(49, 41, parentWriters, itemWriters, multiSelectionWriters, new InventoryNullDetailsWriter(), world);
        _itemDetailsScreen.Position = new Point(_inventoryListScreen.Width + 1, 0);

        _inventoryListScreen.OnSelectedRowsUpdated += OnSelectedItemsUpdated;

        ContainedScreen.Children.Add(_itemDetailsScreen);
        ContainedScreen.Children.Add(_inventoryListScreen);
    }

    public void SetOwner(Humanoid owner, ItemTargetAbility ability)
    {
        _owner = owner;
        _ability = ability;
        _footer.SetAbility(ability);
        _inventoryListScreen.SetItems(owner.GetItems().Where(x => ability.ValidateTargetItem(x)).ToList());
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

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.Escape) || keyboard.IsKeyPressed(Keys.I))
        {
            OnCloseSignal.Invoke();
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
        else if (keyboard.IsKeyPressed(Keys.F))
        {
            if (_selectedItems.Count == 1)
            {
                OnCastOnItemSignal.Invoke(_selectedItems.First(), _ability);
                return true;
            }
        }

        return false;
    }
}