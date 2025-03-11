using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.Demo.Items;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.Input;
using SadConsole.StringParser;

namespace ConsoleRoguelike.Application.Screens;

public class InventoryScreen : ScreenSurface
{
    public delegate void OnCloseSignalEvent();
    public event OnCloseSignalEvent OnCloseSignal;
    
    private readonly ScreenSurface _header;
    private readonly ScreenSurface _contents;
    private readonly ScreenSurface _selectorSurface;
    private int _selectedItemIndex = -1;
    private List<Item> _items;
    private Point LastMousePosition = Point.None;
    public InventoryScreen(int screenWidth, int screenHeight) : base(screenWidth, screenHeight)
    {
        UseMouse = false;
        _header = new ScreenSurface(Width, 2);
        _header.Position = new(0, 0);
        _header.UseMouse = false;

        PrintHeader();

        _contents = new Console(Width - 1, Height - 2);
        _contents.Position = new(1, 2);
        _contents.UseMouse = true;

        _selectorSurface = new Console(1, Height - 2);
        _selectorSurface.Position = new(0, 2);
        _selectorSurface.UseMouse = true;

        Children.Add(_header);
        Children.Add(_contents);
        Children.Add(_selectorSurface);

        _contents.MouseMove += OnContentsMouseMoved;
        _selectorSurface.MouseMove += OnSelectorMouseMoved;
    }

    private void PrintHeader()
    {
        //_header.Print(0, 0, $"{(char)179}");
        _header.Print(0, 0, StringAlignment.Center("Item", 99));
        _header.Print(99, 0, $"{(char)179}");
        _header.Print(100, 0, StringAlignment.Center("Weight", 10));
        _header.Print(110, 0, $"{(char)179}");
        _header.Print(111, 0, StringAlignment.Center("Cond.", 10));
        //_header.Print(121, 0, $"{(char)179}");

        _header.Print(0, 1, $"{(char)196}");
        _header.Print(1, 1, new string((char)196, 98));
        _header.Print(99, 1, $"{(char)197}");
        _header.Print(100, 1, new string((char)196, 10));
        _header.Print(110, 1, $"{(char)197}");
        _header.Print(111, 1, new string((char)196, 10));
        //_header.Print(121, 1, $"{(char)197}");
    }

    private void OnContentsMouseMoved(object sender, MouseScreenObjectState state)
    {
        if (state.IsOnScreenObject && 
            state.CellPosition.Y < _items.Count && 
            _selectedItemIndex != state.CellPosition.Y &&
            state.Mouse.ScreenPosition != LastMousePosition)
        {
            LastMousePosition = state.Mouse.ScreenPosition;
            SelectItem(state.CellPosition.Y);
        }
    }

    

    private void OnSelectorMouseMoved(object sender, MouseScreenObjectState state)
    {
        if (state.IsOnScreenObject &&
            state.CellPosition.Y < _items.Count &&
            _selectedItemIndex != state.CellPosition.Y &&
            state.Mouse.ScreenPosition != LastMousePosition)
        {
            LastMousePosition = state.Mouse.ScreenPosition;
            SelectItem(state.CellPosition.Y);
        }
    }

    private void SelectItem(int index)
    {
        if (_selectedItemIndex != -1)
            _selectorSurface.Print(0, _selectedItemIndex, $" ");

        _selectedItemIndex = index;
        _selectorSurface.Print(0, index, $"{(char)175}");
    }

    public void LoadItems(IEnumerable<Item> items)
    {
        _items = new List<Item>(items);
        PrintItems();
    }

    private void PrintItems()
    {
        _contents.Clear();
        for (int i = 0; i < _items.Count; i++)
        {
            _contents.Print(0, i, CreateItemString(_items[i]));
        }
    }

    private ColoredString CreateItemString(Item item)
    {
        string conditionValue = $"{item.Condition.CurrentValue}/{item.Condition.MaxValue}";
        int conditionRatio = item.Condition.CurrentValue / item.Condition.MaxValue;
        string nameString = $"{StringAlignment.Left(item.GetType().Name, 98)}{(char)179}";
        string weightString = $"{StringAlignment.Center(item.Weight + "kg", 10)}{(char)179}";
        string conditionString = $"[c:r f:{ColorFromCondition(item.Condition.CurrentValue)}]{StringAlignment.Center(conditionValue, 10)}[c:u]";
        
        IParser parser = new Default();
        return parser.Parse($"{nameString}{weightString}{conditionString}");
    }

    private static string ColorFromCondition(int conditionPercentage)
    {
        if (conditionPercentage > 75)
            return "ansigreen";

        if (conditionPercentage > 50)
            return "ansiyellowbright";

        if (conditionPercentage > 25)
            return "ansiyellow";

        return "ansired";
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
            SelectItem((_selectedItemIndex - 1).Modulo(_items.Count));
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.S) || keyboard.IsKeyPressed(Keys.Down))
        {
            SelectItem((_selectedItemIndex + 1).Modulo(_items.Count));
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.D)) //Drop
        {
            if (_selectedItemIndex != -1) 
            {
                GameState
                return true;
            }
            
        }

        return false;
    }
}