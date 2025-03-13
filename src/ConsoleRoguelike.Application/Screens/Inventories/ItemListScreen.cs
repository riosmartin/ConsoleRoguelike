using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Items;
using SadConsole.Ansi;
using SadConsole.Input;
using SadConsole.StringParser;
using System;
using System.Reflection;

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

    private List<ItemContainerRow> _rows;
    private List<ItemStack> _itemStacks;
    private Humanoid _owner;
    private int _selectedItemIndex = -1;
    private int _highlightedItemIndex = -1;
    private Point LastMousePosition = Point.None;
    private int TopVisibleRow = 0;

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
        _selectorSurface.MouseButtonClicked += OnSelectorMouseClicked;
        _contents.MouseButtonClicked += OnContentsMouseClicked;
    }

    public void SetOwner(Humanoid owner)
    {
        Clear();
        _owner = owner;
        CreateItemStacks(new List<Item>(_owner.Inventory.GetItems()));
        CreateRows();
        RedrawRows();
    }

    private void CreateItemStacks(List<Item> items)
    {
        _itemStacks = new List<ItemStack>();
        foreach(Item item in items)
        {
            ItemStack itemStack = _itemStacks.SingleOrDefault(x => x.BaseItemType == item.GetType());
            if (itemStack is null)
            {
                itemStack = new ItemStack(item);
                _itemStacks.Add(itemStack);
            } else
            {
                itemStack.AddItem(item);
            }
        }
    }

    private void CreateRows()
    {
        _rows = new List<ItemContainerRow>();
        foreach (ItemStack stack in _itemStacks)
        {
            _rows.Add(new ItemStackItemContainerRow(stack, false));
        }
    }

    private void ExpandRow(int index)
    {
        ItemStackItemContainerRow stackRow = _rows[index] as ItemStackItemContainerRow;
        stackRow.Expand();
        int currentRow = index + 1;
        foreach (Item item in stackRow.ItemStack.Items)
        {
            _rows.Insert(currentRow, new ItemItemContainerRow(item));
        }
    }

    private void CollapseRow(int index)
    {
        ItemStackItemContainerRow stackRow = (ItemStackItemContainerRow)_rows[index];
        stackRow.Collapse();
        _rows.RemoveRange(index + 1, stackRow.Count());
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

    private void OnContentsMouseClicked(object sender, MouseScreenObjectState state)
    {
        /*
        if (state.IsOnScreenObject && state.CellPosition.Y < _items.Count)
        {
            SelectItem(state.CellPosition.Y);
        }*/
    }

    private void OnSelectorMouseClicked(object sender, MouseScreenObjectState state)
    {
        if (state.IsOnScreenObject && state.CellPosition.Y < _rows.Count)
        {
            int rowIndex = state.CellPosition.Y + TopVisibleRow;
            if (_rows[rowIndex] is ItemStackItemContainerRow stackRow && stackRow.Count() > 1)
            {
                if (stackRow.IsExpanded)
                    CollapseRow(rowIndex);
                else
                    ExpandRow(rowIndex);

                RedrawRows();
            }
        }
    }

    private void OnContentsMouseMoved(object sender, MouseScreenObjectState state)
    {
        /*
        if (state.IsOnScreenObject &&
            state.CellPosition.Y < _items.Count &&
            _selectedItemIndex != state.CellPosition.Y &&
            state.Mouse.ScreenPosition != LastMousePosition)
        {
            LastMousePosition = state.Mouse.ScreenPosition;
            HighlightItem(state.CellPosition.Y);
            
        }*/
    }

    private void OnSelectorMouseMoved(object sender, MouseScreenObjectState state)
    {
        /*
        if (state.IsOnScreenObject &&
            state.CellPosition.Y < _items.Count &&
            _selectedItemIndex != state.CellPosition.Y &&
            state.Mouse.ScreenPosition != LastMousePosition)
        {
            LastMousePosition = state.Mouse.ScreenPosition;
            HighlightItem(state.CellPosition.Y);
        }
        */
    }

    public void SelectPreviousItem()
    {
        //SelectItem((_selectedItemIndex - 1).Modulo(_items.Count));
    }

    public void SelectNextItem()
    {
        //SelectItem((_selectedItemIndex + 1).Modulo(_items.Count));
    }

    public Item GetSelectedItem()
    {
        return null;
        /*
        if (_selectedItemIndex == -1)
            return null;

        return _items[_selectedItemIndex];*/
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
        /*
        if (_selectedItemIndex != -1)
            _selectorSurface.Print(0, _selectedItemIndex, $" ");

        _selectedItemIndex = index;
        _selectorSurface.Print(0, index, $"{(char)175}");
        OnItemSelectedEvent.Invoke(_items[index]);*/
    }

    private void RedrawRows()
    {
        Clear();
        //TODO : implement Scrolling
        for (int i = 0; i < Math.Min(_rows.Count, Height); i++)
        {
            ItemContainerRow row = _rows[i + TopVisibleRow];

            if (row is ItemStackItemContainerRow stackRow)
            {
                PrintItemStackRow(stackRow, i);
            }
            else if (row is ItemItemContainerRow itemRow)
            {
                int nextRowIndex = i + TopVisibleRow + 1;
                string prefix = nextRowIndex >= _rows.Count || _rows[nextRowIndex] is ItemStackItemContainerRow ? $"{(char)192} " : $"{(char)195} ";
                PrintItemRow(itemRow, i, prefix);
            }
        }
    }


    private void PrintItemStackRow(ItemStackItemContainerRow row, int y)
    {
        if (row.Count() == 1)
        {
            _contents.Print(0, y, CreateItemString(row.ItemStack.First()));
        } 
        else
        {
            _contents.Print(0, y, CreateItemStackString(row.ItemStack));
            if (row.IsExpanded)
                _selectorSurface.Print(0, y, "-");
            else
                _selectorSurface.Print(0, y, "+");
        }
    }

    private void PrintItemRow(ItemItemContainerRow row, int y,string prefix)
    {
        _contents.Print(0, y, CreateItemString(row.Item, prefix));
    }

    private ColoredString CreateItemStackString(ItemStack itemStack)
    {
        string conditionValue = $"{itemStack.AverageCondition}/{itemStack.MaxCondition}";
        string nameString = $"{StringAlignment.Left($"{itemStack.Count()} {itemStack.Name}{(itemStack.Count() > 1 ? "s" : "")}", _nameLength - 1)}{(char)179}";
        string weightString = $"{StringAlignment.Center(itemStack.Weight + "kg", _weightLength)}{(char)179}";
        string conditionString = $"[c:r f:{ColorFromCondition(itemStack.AverageCondition)}]{StringAlignment.Center(conditionValue, _conditionLength)}[c:u]";

        IParser parser = new Default();
        return parser.Parse($"{nameString}{weightString}{conditionString}");
    }

    private ColoredString CreateItemString(Item item, string prefix = "")
    {
        string conditionValue = $"{item.Condition.CurrentValue}/{item.Condition.MaxValue}";
        string equippedString = $"{(item is Equipment equipment && _owner.LocateEquipment(equipment) is not null ? "(E) " : "")}";
        string nameString = $"{StringAlignment.Left($"{prefix}{equippedString}{item.GetType().Name}", _nameLength - 1)}{(char)179}";
        string weightString = $"{StringAlignment.Center(item.Weight + "kg", _weightLength)}{(char)179}";
        string conditionString = $"[c:r f:{ColorFromCondition(item.Condition.CurrentValue)}]{StringAlignment.Center(conditionValue, _conditionLength)}[c:u]";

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
}