using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Columns;
using ConsoleRoguelike.Application.Screens.Inventories.ItemLists.Rows;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Equipments;
using ConsoleRoguelike.GameRules.Items;
using SadConsole;
using SadConsole.Input;
using SadConsole.StringParser;
using System.Data.Common;

namespace ConsoleRoguelike.Application.Screens.Inventories.ItemLists;

public class ItemListScreen : ScreenSurface
{
    public delegate void RowsNotification(List<ItemStack> selectedItemStacks);
    public event RowsNotification OnSelectedRowsUpdated;

    private readonly ScreenSurface _header;
    private readonly ScreenSurface _contents;
    private readonly ScreenSurface _selectorSurface;

    private readonly List<ItemListColumn> _columns;

    private readonly int _nameLength;
    private readonly int _weightLength = 10;
    private readonly int _conditionLength = 10;

    private readonly List<ItemContainerRow> _rows;

    private Humanoid _owner;

    private Point LastMousePosition = Point.None;
    private int TopVisibleRow = 0;


    public ItemListScreen(int width, int height, List<ItemListColumn> columns) : base(width, height)
    {
        if (columns.Sum(x => x.Width) + columns.Count - 1> Width)
            throw new ArgumentException("Sum of columns' width exceedes ItemListScreen's Width");

        _rows = new List<ItemContainerRow>();
        _columns = columns;

        FocusOnMouseClick = false;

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
        List<ItemStack> itemStacks = CreateItemStacks(new List<Item>(GetOwnerItems()));
        CreateRows(itemStacks);
        RedrawScreen();
    }

    private List<Item> GetOwnerItems()
    {
        return _owner.Inventory.GetItems();
    }

    private List<ItemStack> CreateItemStacks(List<Item> items)
    {
        List<ItemStack> itemStacks = new List<ItemStack>();
        foreach (Item item in items)
        {
            ItemStack itemStack = itemStacks.SingleOrDefault(x => x.BaseItemType == item.GetType());
            if (itemStack is null)
            {
                itemStack = new ItemStack(item);
                itemStacks.Add(itemStack);
            }
            else
            {
                itemStack.AddItem(item);
            }
        }
        return itemStacks;
    }

    private void CreateRows(List<ItemStack> itemStacks)
    {
        _rows.Clear();
        foreach (ItemStack stack in itemStacks)
        {
            _rows.Add(new ItemStackItemContainerRow(stack, false));
        }
    }

    private void ToggleCollapseRow(int index)
    {
        ItemStackItemContainerRow stackRow = (ItemStackItemContainerRow)_rows[index];
        if (stackRow.IsExpanded)
            CollapseRow(index);
        else
            ExpandRow(index);
    }

    private void ExpandRow(int index)
    {
        ItemStackItemContainerRow stackRow = _rows[index] as ItemStackItemContainerRow;
        stackRow.Expand();
        int currentRow = index + 1;
        foreach (Item item in stackRow.ItemStack.Items)
        {
            _rows.Insert(currentRow, new ItemItemContainerRow(item));
            if (stackRow.IsSelected)
                SelectRow(currentRow);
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
        //_highlightedItemIndex = -1;
    }

    private void PrintHeader()
    {
        int x = 0;
        for (int i = 0; i < _columns.Count; i++)
        {
            ItemListColumn column = _columns[i];
            _header.Print(x, 0, column.GetHeader());
            _header.Print(x, 1, new string((char)196, column.Width));
            if (i < _columns.Count - 1)
            {
                _header.Print(x + column.Width, 0, $"{(char)179}");
                _header.Print(x + column.Width, 1, $"{(char)197}");
            }

            x += column.Width + 1;
        }

        /*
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
        _header.Print(_nameLength + 2 + _weightLength, 1, new string((char)196, _conditionLength));*/
    }

    private void OnContentsMouseClicked(object sender, MouseScreenObjectState state)
    {
        if (state.IsOnScreenObject && state.CellPosition.Y < _rows.Count)
        {
            bool shiftPressed = Game.Instance.Keyboard.IsKeyDown(Keys.LeftShift);
            OnRowManuallySelected(state.CellPosition.Y + TopVisibleRow, shiftPressed);
        }
    }

    private void OnSelectorMouseClicked(object sender, MouseScreenObjectState state)
    {
        if (state.IsOnScreenObject && state.CellPosition.Y < _rows.Count)
        {
            int rowIndex = state.CellPosition.Y + TopVisibleRow;
            if (_rows[rowIndex] is ItemStackItemContainerRow stackRow && stackRow.Count() > 1)
            {
                ToggleCollapseRow(rowIndex);
                RedrawScreen();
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

    public void HighlightItem(int index)
    {
        /*
        if (_highlightedItemIndex != -1 && _highlightedItemIndex != _selectedRows)
            _selectorSurface.Print(0, _highlightedItemIndex, $" ");

        _highlightedItemIndex = index;

        if (index == _selectedRows)
            return;

        _selectorSurface.Print(0, index, "-");*/
    }

    private void OnRowManuallySelected(int rowIndex, bool multiSelect)
    {
        if (!multiSelect)
        {
            if (_rows[rowIndex] is ItemStackItemContainerRow stackRow2 && stackRow2.Count() > 1)
            {
                ToggleCollapseRow(rowIndex);
                RedrawScreen();
                return;
            }

            foreach (int selectedRowIndex in GetSelectedRowIndexes())
            {
                UnselectRow(selectedRowIndex);
            }
        }

        ToggleRowSelection(rowIndex);

        if (_rows[rowIndex] is ItemStackItemContainerRow stackRow && stackRow.IsExpanded)
        {
            if (stackRow.IsSelected)
            {
                for (int i = rowIndex + 1; i <= rowIndex + stackRow.Count(); i++)
                {
                    if (!_rows[i].IsSelected)
                        SelectRow(i);
                }
            }
            else
            {
                for (int i = rowIndex + 1; i <= rowIndex + stackRow.Count(); i++)
                {
                    UnselectRow(i);
                }
            }
        }
        else if (_rows[rowIndex] is ItemItemContainerRow itemRow)
        {
            if (!itemRow.IsSelected)
            {
                int parentRowIndex = GetParentRowIndex(rowIndex);
                if (_rows[parentRowIndex].IsSelected)
                    UnselectRow(parentRowIndex);
            }
        }

        OnSelectedRowsUpdated.Invoke(CreateItemStacks(GetSelectedItems()));
    }

    private List<int> GetSelectedRowIndexes()
    {
        List<int> selectedRowsIndexes = new List<int>();
        for (int i = 0; i < _rows.Count; i++)
        {
            if (_rows[i].IsSelected)
                selectedRowsIndexes.Add(i);
        }
        return selectedRowsIndexes;
    }

    public int GetParentRowIndex(int rowIndex)
    {
        if (_rows[rowIndex] is ItemStackItemContainerRow)
            throw new Exception("Can't search for a stack row's parent");

        while (_rows[rowIndex] is not ItemStackItemContainerRow)
        {
            rowIndex--;
            if (_rows[rowIndex] is ItemStackItemContainerRow)
                return rowIndex;
        }

        throw new Exception("Could not find parent");
    }

    private void ToggleRowSelection(int rowIndex)
    {
        if (_rows[rowIndex].IsSelected)
            UnselectRow(rowIndex);
        else
            SelectRow(rowIndex);
    }

    public List<Item> GetSelectedItems()
    {
        List<Item> selectedItems = new List<Item>();
        foreach (ItemContainerRow row in _rows)
        {
            if (row.IsSelected)
                selectedItems.AddRange(row.GetItems());
        }
        return selectedItems.Distinct().ToList();
    }

    public void UnselectRow(int rowIndex)
    {
        if (!_rows[rowIndex].IsSelected)
            throw new Exception("Tried to unselect an non selected item");

        _rows[rowIndex].Unselect();
        RestoreRowColors(rowIndex - TopVisibleRow);
    }

    public void SelectRow(int rowIndex)
    {
        if (_rows[rowIndex].IsSelected)
            throw new Exception("Tried to select an already selected item");

        _rows[rowIndex].Select();
        InvertRowColors(rowIndex - TopVisibleRow);
    }

    private void InvertRowColors(int index)
    {
        for (int i = 0; i < _contents.Width; i++)
        {
            _contents.SetBackground(i, index, Color.AnsiWhite);
            _contents.SetForeground(i, index, Color.White);
        }
    }

    private void RestoreRowColors(int index)
    {
        for (int i = 0; i < _contents.Width; i++)
        {
            _contents.SetBackground(i, index, Color.Black);
            _contents.SetForeground(i, index, Color.White);
        }
    }

    private void RedrawScreen()
    {
        RedrawRows();
        RedrawFooter();
    }

    private void RedrawRows()
    {
        Clear();
        //TODO : implement Scrolling
        for (int i = 0; i < Math.Min(_rows.Count, Height - 1); i++)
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

            if (row.IsSelected)
                InvertRowColors(i);
            else
                RestoreRowColors(i);
        }
    }

    private void RedrawFooter()
    {
        ColoredString footerText = CreateFooterString(GetOwnerItems());
        _contents.Print(Width / 2 - footerText.Length / 2, _contents.Height - 1, footerText);
    }

    private ColoredString CreateFooterString(List<Item> items)
    {
        List<Item> selectedItems = GetSelectedItems();

        float totalWeight = items.Sum(x => x.Weight);
        int itemCount = items.Count;

        string text = $"[c:r b:AnsiWhite][c:r f:AnsiBlack]< {itemCount} Items ({totalWeight}kg) >";

        IParser parser = new Default();
        return parser.Parse($"{text}");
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

    private void PrintItemRow(ItemItemContainerRow row, int y, string prefix)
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