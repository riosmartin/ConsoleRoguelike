using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.Input;
using SadConsole.StringParser;
using SadConsole.StringParser.BBCode;

namespace ConsoleRoguelike.Application.Screens.Inventories;

public class ItemListScreen : ScreenSurface
{
    public delegate void ItemNotification(Item item);
    public event ItemNotification OnItemSelectedEvent;

    private readonly ScreenSurface _header;
    private readonly ScreenSurface _contents;
    private readonly ScreenSurface _selectorSurface;

    private readonly int _nameLength;
    private readonly int _weightLength = 10;
    private readonly int _conditionLength = 10;
    

    private List<Item> _items;
    private Humanoid _owner;
    private int _selectedItemIndex = -1;
    private int _highlightedItemIndex = -1;
    private Point LastMousePosition = Point.None;

    public ItemListScreen(int width, int height) : base(width, height)
    {
        _header = new ScreenSurface(Width, 2);
        _header.Position = new(0, 0);
        _header.UseMouse = false;

        _nameLength = width - _weightLength - _conditionLength - 2;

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
        _contents.MouseButtonClicked += OnContentsMouseClicked;
    }

    public void SetOwner(Humanoid owner)
    {
        Clear();
        _owner = owner;
        _items = new List<Item>(_owner.Inventory.GetItems());
        PrintItems();
    }

    private void Clear()
    {
        _contents.Clear();
        _selectorSurface.Clear();
        _selectedItemIndex = -1;
        _highlightedItemIndex = -1;
    }

    private void PrintHeader()
    {
        _header.Print(0, 0, StringAlignment.Center("Item", _nameLength));
        _header.Print(_nameLength, 0, $"{(char)179}");
        _header.Print(_nameLength + 1, 0, StringAlignment.Center("Weight", _weightLength));
        _header.Print(_nameLength + 1 + _weightLength, 0, $"{(char)179}");
        _header.Print(_nameLength + 2 + _weightLength, 0, StringAlignment.Center("Cond.", _conditionLength));

        _header.Print(0, 1, $"{(char)196}");
        _header.Print(1, 1, new string((char)196, _nameLength - 1));
        _header.Print(_nameLength, 1, $"{(char)197}");
        _header.Print(_nameLength + 1, 1, new string((char)196, _weightLength));
        _header.Print(_nameLength + 1 + _weightLength, 1, $"{(char)197}");
        _header.Print(_nameLength + 2 + _weightLength, 1, new string((char)196, _conditionLength));
    }

    private ColoredString CreateItemString(Item item)
    {
        string conditionValue = $"{item.Condition.CurrentValue}/{item.Condition.MaxValue}";
        string equippedString = $"{(item is Equipment equipment && _owner.LocateEquipment(equipment) is not null ? "(E)" : "")}";
        string nameString = $"{StringAlignment.Left($"{equippedString} {item.GetType().Name}", _nameLength - 1)}{(char)179}";
        string weightString = $"{StringAlignment.Center(item.Weight + "kg", _weightLength)}{(char)179}";
        string conditionString = $"[c:r f:{ColorFromCondition(item.Condition.CurrentValue)}]{StringAlignment.Center(conditionValue, _conditionLength)}[c:u]";

        IParser parser = new Default();
        return parser.Parse($"{nameString}{weightString}{conditionString}");
    }

    private void OnContentsMouseClicked(object sender, MouseScreenObjectState state)
    {
        if (state.IsOnScreenObject && state.CellPosition.Y < _items.Count)
        {
            SelectItem(state.CellPosition.Y);
        }
    }

    private void OnContentsMouseMoved(object sender, MouseScreenObjectState state)
    {
        if (state.IsOnScreenObject &&
            state.CellPosition.Y < _items.Count &&
            _selectedItemIndex != state.CellPosition.Y &&
            state.Mouse.ScreenPosition != LastMousePosition)
        {
            LastMousePosition = state.Mouse.ScreenPosition;
            HighlightItem(state.CellPosition.Y);
            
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
            HighlightItem(state.CellPosition.Y);
        }
    }

    public void SelectPreviousItem()
    {
        SelectItem((_selectedItemIndex - 1).Modulo(_items.Count));
    }

    public void SelectNextItem()
    {
        SelectItem((_selectedItemIndex + 1).Modulo(_items.Count));
    }

    public Item GetSelectedItem()
    {
        if (_selectedItemIndex == -1)
            return null;

        return _items[_selectedItemIndex];
    }

    public void HighlightItem(int index)
    {
        if (_highlightedItemIndex != -1 && _highlightedItemIndex != _selectedItemIndex)
            _selectorSurface.Print(0, _highlightedItemIndex, $" ");

        _highlightedItemIndex = index;

        if (index == _selectedItemIndex)
            return;

        _selectorSurface.Print(0, index, "-");
    }

    public void SelectItem(int index)
    {
        if (_selectedItemIndex != -1)
            _selectorSurface.Print(0, _selectedItemIndex, $" ");

        _selectedItemIndex = index;
        _selectorSurface.Print(0, index, $"{(char)175}");
        OnItemSelectedEvent.Invoke(_items[index]);
    }

    private void PrintItems()
    {
        for (int i = 0; i < _items.Count; i++)
        {
            PrintItem(i);
        }
    }

    private void PrintItem(int index)
    {
        _contents.Print(0, index, CreateItemString(_items[index]));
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
}