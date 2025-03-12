using ConsoleRoguelike.GameRules.Items;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Inventories;

public class InventoryScreen : ScreenSurface
{
    private readonly ItemListScreen _itemListScreen;
    private readonly ItemDetailsScreen _itemDetailsScreen;

    public delegate void OnCloseSignalEvent();
    public event OnCloseSignalEvent OnCloseSignal;

    public InventoryScreen() : base(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2)
    {
        UseMouse = false;

        _itemListScreen = new ItemListScreen(RootScreen.ScreenSize.X - 62, 41);
        MarginContainer itemListContainer = new MarginContainer("ITEMS", _itemListScreen);

        _itemDetailsScreen = new ItemDetailsScreen();
        _itemDetailsScreen.Position = new Point(itemListContainer.Width, 0);

        _itemListScreen.OnItemSelectedEvent += OnItemSelected;

        Children.Add(_itemDetailsScreen);
        Children.Add(itemListContainer);
    }

    public void LoadItems(IEnumerable<Item> items)
    {
        _itemListScreen.LoadItems(items);
    }

    public void OnItemSelected(Item item)
    {
        _itemDetailsScreen.UpdateView(item);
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
            _itemListScreen.SelectPreviousItem();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.S) || keyboard.IsKeyPressed(Keys.Down))
        {
            _itemListScreen.SelectNextItem();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.D)) //Drop
        {
            /*
            if (_selectedItemIndex != -1)
            {
                //GameState
                return true;
            }*/
        }
        else if (keyboard.IsKeyPressed(Keys.E)) //Equip
        {
            /*
            if (_selectedItemIndex != -1)
            {
                //GameState
                return true;
            }*/
        }

        return false;
    }
}