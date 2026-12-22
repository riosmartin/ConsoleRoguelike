using ConsoleRoguelike.Application.Shared;
using ConsoleRoguelike.Application.Utils;
using SadConsole.Input;
using SadConsole.Quick;

namespace ConsoleRoguelike.Application.Screens.Lists;

public class ListScreen<ParentType, ChildType> : MarginContainer where ParentType : Parent<ChildType>
{
    private readonly int _visibleRowCount;

    public delegate void RowsNotification(List<ParentType> selectedParents, List<ChildType> selectedChildren);
    public event RowsNotification OnSelectedRowsUpdated;

    private readonly ScreenSurface _header;
    private readonly ScreenSurface _contents;
    private readonly ScreenSurface _selectorSurface;
    protected readonly ListFooter<ParentType> _footer;
    protected readonly List<ListColumn<ParentType, ChildType>> _columns;
    protected readonly List<ListRow> _rows;
    private readonly ListOptions _options;
    private List<ParentType> _data;
    private int _topVisibleRow = 0;
    public int SelectedRowIndex => _rows.FindIndex(row => row.IsSelected);
    public IEnumerable<ParentType> ExpandedParents => _rows.OfType<ParentRow<ParentType, ChildType>>()
                                                           .Where(row => row.IsExpanded)
                                                           .Select(row => row.GetElement());

    public ListScreen(string title, 
                      int width, 
                      int height, 
                      List<ListColumn<ParentType, ChildType>> columns,
                      ListOptions options,
                      ListFooter<ParentType> footer = null) : base(title, new ScreenSurface(width, height))
    {
        if (columns.Sum(x => x.Width) + columns.Count > Width)
            throw new ArgumentException("Sum of columns' width exceedes ItemListScreen's Width");

        _visibleRowCount = height - 3;

        _options = options;
        _rows = new List<ListRow>();
        _columns = columns;
        _footer = footer;

        FocusOnMouseClick = false;

        _header = new ScreenSurface(Width, 2);
        _header.Position = new(0, 0);
        _header.UseMouse = false;

        PrintHeader();


        _contents = new Console(ContainedScreen.Width - 1, ContainedScreen.Height - 2);
        _contents.Position = new(1, 2);
        _contents.UseMouse = true;

        _selectorSurface = new Console(1, ContainedScreen.Height - 2);
        _selectorSurface.Position = new(0, 2);
        _selectorSurface.UseMouse = true;

        ContainedScreen.Children.Add(_header);
        ContainedScreen.Children.Add(_contents);
        ContainedScreen.Children.Add(_selectorSurface);

        _selectorSurface.MouseButtonClicked += OnSelectorMouseClicked;
        _contents.MouseButtonClicked += OnContentsMouseClicked;

        RegisterMouseWheelHandlers();
    }

    private void RegisterMouseWheelHandlers()
    {
        // SadConsole sends mouse input to the surface under the pointer, including the list's child surfaces.
        this.WithMouse(ScrollFromMouse);
        ContainedScreen.WithMouse(ScrollFromMouse);
        _contents.WithMouse(ScrollFromMouse);
        _selectorSurface.WithMouse(ScrollFromMouse);
    }

    private void ToggleCollapseRow(int index)
    {
        ParentRow<ParentType, ChildType> parentRow = (ParentRow<ParentType, ChildType>)_rows[index];
        if (parentRow.IsExpanded)
            CollapseRow(index);
        else
            ExpandRow(index);
    }

    private void ExpandRow(int index)
    {
        ParentRow<ParentType, ChildType> parentRow = (ParentRow<ParentType, ChildType>)_rows[index];
        parentRow.Expand();
        int currentRow = index + 1;
        if (DisplaysChildRows(parentRow))
        {
            foreach (ChildType element in parentRow.GetChildren())
            {
                _rows.Insert(currentRow, new ChildRow<ChildType>(element));
                if (_options.AllowMultiselect && parentRow.IsSelected)
                    SelectRow(currentRow);
                currentRow++;
            }
        }
    }

    private void CollapseRow(int index)
    {
        ParentRow<ParentType, ChildType> parentRow = (ParentRow<ParentType, ChildType>)_rows[index];
        parentRow.Collapse();
        if (!DisplaysChildRows(parentRow))
            return;
        int childCount = parentRow.GetChildren().Count;
        _topVisibleRow = Math.Max(0, _topVisibleRow - parentRow.Count);
        for(int i = index + 1; i <= index + childCount; i++)
        {
            if (_rows[i].IsSelected)
                UnselectRow(i);
        }
        _rows.RemoveRange(index + 1, childCount);
    }

    private bool DisplaysChildRows(ParentRow<ParentType, ChildType> parentRow)
    {
        return parentRow.GetChildren().Count > 1 || (parentRow.GetChildren().Count > 0 && _options.ExpandSingleItem);
    }

    /// <summary>
    /// Fills the list again. Nothing stays selected. Callers restoring the selection can defer its notification.
    /// </summary>
    public void SetData(List<ParentType> data, Predicate<ParentType> shouldExpand = null, bool notifySelectionCleared = true)
    {
        bool hadSelection = SelectedRowIndex >= 0;
        Clear();
        _data = data;
        CreateRows(data);
        if (shouldExpand is not null)
        {
            for (int index = 0; index < _rows.Count; index++)
            {
                if (_rows[index] is ParentRow<ParentType, ChildType> parent && DisplaysChildRows(parent) && shouldExpand(parent.GetElement()))
                    ExpandRow(index);
            }
        }
        _topVisibleRow = Math.Clamp(_topVisibleRow, 0, Math.Max(0, _rows.Count - _visibleRowCount));
        RedrawScreen();
        if (hadSelection && notifySelectionCleared)
            UpdateSelectedRows();
    }

    public bool ProcessNavigation(SadConsole.Input.Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.W) || keyboard.IsKeyPressed(Keys.Up))
            MoveSelection(-1);
        else if (keyboard.IsKeyPressed(Keys.S) || keyboard.IsKeyPressed(Keys.Down))
            MoveSelection(1);
        else if (keyboard.IsKeyPressed(Keys.Space))
            ExpandOrCollapseSelection();
        else if (keyboard.IsKeyPressed(Keys.A) || keyboard.IsKeyPressed(Keys.Left))
            NavigateGroup(expand: false);
        else if (keyboard.IsKeyPressed(Keys.D) || keyboard.IsKeyPressed(Keys.Right))
            NavigateGroup(expand: true);
        else
            return false;

        return true;
    }

    private void NavigateGroup(bool expand)
    {
        int index = SelectedRowIndex;
        if (index < 0)
            return;

        if (_rows[index] is ParentRow<ParentType, ChildType> parent)
        {
            if (!DisplaysChildRows(parent))
                return;
            if (parent.IsExpanded != expand)
                ExpandOrCollapseSelection();
            else if (expand)
                SelectVisibleRow(index + 1);
        }
        else if (!expand)
            SelectVisibleRow(GetParentRowIndex(index));
    }

    public void MoveSelection(int delta)
    {
        int current = SelectedRowIndex;
        SelectVisibleRow(current < 0 ? _topVisibleRow : current + delta);
    }

    public void SelectVisibleRow(int index)
    {
        if (_rows.Count == 0)
            return;

        index = Math.Clamp(index, 0, _rows.Count - 1);
        foreach (int selected in GetSelectedRowIndexes().Where(x => x != index))
            UnselectRow(selected);
        if (!_rows[index].IsSelected)
            SelectRow(index);
        _topVisibleRow = Math.Clamp(_topVisibleRow, Math.Max(0, index - _visibleRowCount + 1), index);
        RefreshSelection();
    }

    public void ClearSelection()
    {
        List<int> selected = GetSelectedRowIndexes();
        if (selected.Count == 0)
            return;

        foreach (int index in selected)
            _rows[index].Unselect();
        RefreshSelection();
    }

    public void ExpandOrCollapseSelection()
    {
        int row = SelectedRowIndex;
        if (row >= 0 && _rows[row] is ParentRow<ParentType, ChildType> parent && DisplaysChildRows(parent))
        {
            ToggleCollapseRow(row);
            RefreshSelection();
        }
    }

    public void RefreshSelection()
    {
        RedrawScreen();
        UpdateSelectedRows();
    }

    private bool ScrollFromMouse(IScreenObject _, MouseScreenObjectState state)
    {
        if (!state.IsOnScreenObject || state.Mouse.ScrollWheelValueChange == 0)
            return false;

        int previous = _topVisibleRow;
        // SadConsole reports the previous wheel value minus the current one.
        if (state.Mouse.ScrollWheelValueChange < 0)
            ScrollUp();
        else
            ScrollDown();
        return _topVisibleRow != previous;
    }

    private void CreateRows(List<ParentType> data)
    {
        _rows.Clear();
        foreach (ParentType parent in data)
        {
            _rows.Add(new ParentRow<ParentType, ChildType>(parent, parent.Children));
        }
    }

    protected void Clear()
    {
        _contents.Clear();
        _selectorSurface.Clear();
        //_highlightedItemIndex = -1;
    }

    private void PrintHeader()
    {
        int x = 1;
        _header.Print(0, 1, $"{(char)196}");

        for (int i = 0; i < _columns.Count; i++)
        {
            ListColumn<ParentType, ChildType> column = _columns[i];
            _header.Print(x, 0, column.GetHeader());
            _header.Print(x, 1, new string((char)196, column.Width));
            if (i < _columns.Count - 1)
            {
                _header.Print(x + column.Width, 0, $"{(char)179}");
                _header.Print(x + column.Width, 1, $"{(char)197}");
            }

            x += column.Width + 1;
        }
    }

    private void OnContentsMouseClicked(object sender, MouseScreenObjectState state)
    {
        int rowIndex = state.CellPosition.Y + _topVisibleRow;
        if (state.IsOnScreenObject && rowIndex < _rows.Count)
        {
            bool multiSelect = _options.AllowMultiselect && Game.Instance.Keyboard.IsKeyDown(Keys.LeftShift);
            OnRowManuallySelected(rowIndex, multiSelect);
        }
    }

    private void OnSelectorMouseClicked(object sender, MouseScreenObjectState state)
    {
        int rowIndex = state.CellPosition.Y + _topVisibleRow;
        if (state.IsOnScreenObject && rowIndex < _rows.Count)
        {
            if (_rows[rowIndex] is ParentRow<ParentType, ChildType> parentRow && DisplaysChildRows(parentRow))
            {
                ToggleCollapseRow(rowIndex);
                UpdateSelectedRows();
                RedrawScreen();
            }
        }
    }

    public void ScrollUp()
    {
        if (_topVisibleRow > 0)
        {
            _topVisibleRow--;
            RedrawScreen();
        }
    }

    public void ScrollDown()
    {
        if (_topVisibleRow + _visibleRowCount < _rows.Count)
        {
            _topVisibleRow++;
            RedrawScreen();
        }
    }

    private void OnRowManuallySelected(int rowIndex, bool multiSelect)
    {
        if (!multiSelect)
            SingleSelectRow(rowIndex);
        else
            MultiSelectRow(rowIndex);

        UpdateSelectedRows();
    }

    private void UpdateSelectedRows()
    {
        List<ParentType> selectedParents = _rows
                          .Where(x => x is ParentRow<ParentType, ChildType> parentRow && parentRow.IsSelected)
                          .Cast<ParentRow<ParentType, ChildType>>()
                          .Select(x => x.GetElement())
                          .ToList();

        List<ChildType> selectedChildren = _rows
                          .Where(x => x is ChildRow<ChildType> childRow && childRow.IsSelected)
                          .Cast<ChildRow<ChildType>>()
                          .Select(x => x.GetElement())
                          .ToList();

        OnSelectedRowsUpdated?.Invoke(selectedParents, selectedChildren);
    }

    private void SingleSelectRow(int rowIndex)
    {
        IEnumerable<int> otherSelectedIndexes = GetSelectedRowIndexes().Where(x => x != rowIndex);
        foreach (int selectedRowIndex in otherSelectedIndexes)
        {
            UnselectRow(selectedRowIndex);
        }

        if (!otherSelectedIndexes.Any())
            ToggleRowSelection(rowIndex);
        else if (!_rows[rowIndex].IsSelected)
            SelectRow(rowIndex);
    }

    private void MultiSelectRow(int rowIndex)
    {
        ToggleRowSelection(rowIndex);

        if (_rows[rowIndex] is ParentRow<ParentType, ChildType> parentRow && parentRow.IsExpanded)
        {
            if (parentRow.IsSelected)
            {
                for (int i = rowIndex + 1; i <= rowIndex + parentRow.Count; i++)
                {
                    if (!_rows[i].IsSelected)
                        SelectRow(i);
                }
            }
            else
            {
                for (int i = rowIndex + 1; i <= rowIndex + parentRow.Count; i++)
                {
                    UnselectRow(i);
                }
            }
        }
        else if (_rows[rowIndex] is ChildRow<ChildType> childRow)
        {
            if (!childRow.IsSelected)
            {
                int parentRowIndex = GetParentRowIndex(rowIndex);
                if (_rows[parentRowIndex].IsSelected)
                    UnselectRow(parentRowIndex);
            }
        }
    }

    protected List<int> GetSelectedRowIndexes()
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
        if (_rows[rowIndex] is not ChildRow<ChildType>)
            throw new Exception("Can't search for a parent row's parent");

        while (_rows[rowIndex] is ChildRow<ChildType>)
        {
            rowIndex--;
        }

        return rowIndex;
    }

    private void ToggleRowSelection(int rowIndex)
    {
        if (_rows[rowIndex].IsSelected)
            UnselectRow(rowIndex);
        else
            SelectRow(rowIndex);
    }

    public void UnselectRow(int rowIndex)
    {
        if (!_rows[rowIndex].IsSelected)
            throw new Exception("Tried to unselect an non selected item");

        _rows[rowIndex].Unselect();
        InvertRowColors(rowIndex - _topVisibleRow);
    }

    public void SelectRow(int rowIndex)
    {
        if (_rows[rowIndex].IsSelected)
            throw new Exception("Tried to select an already selected item");

        _rows[rowIndex].Select();
        InvertRowColors(rowIndex - _topVisibleRow);
    }

    private void InvertRowColors(int index)
    {
        if (index < 0 || index >= _visibleRowCount)
            return;

        for (int i = 0; i < _contents.Width; i++)
        {
            _contents.SetBackground(i, index, _contents.GetBackground(i, index).InvertColor());
            _contents.SetForeground(i, index, _contents.GetForeground(i, index).InvertColor());
        }
    }

    protected void RedrawScreen()
    {
        RedrawRows();
        if (_footer is not null)
            RedrawFooter();
        SetScrollbar(_topVisibleRow, _visibleRowCount, _rows.Count, ContainedScreen.Position.Y + _contents.Position.Y);
    }

    private void RedrawRows()
    {
        Clear();
        for (int y = 0; y < Math.Min(_rows.Count, _visibleRowCount); y++)
        {
            int currentRowIndex = y + _topVisibleRow;
            ListRow row = _rows[currentRowIndex];

            if (row is ParentRow<ParentType, ChildType> parentRow)
            {
                PrintParentRow(parentRow, y);
            }
            else if (row is ChildRow<ChildType> childRow)
            {
                int nextRowIndex = currentRowIndex + 1;
                string prefix = nextRowIndex >= _rows.Count || _rows[nextRowIndex] is ParentRow<ParentType, ChildType> ? $"{(char)192} " : $"{(char)195} ";
                PrintChildRow(childRow, y, prefix);
            }

            if (row.IsSelected)
                InvertRowColors(y);
        }
    }

    private void RedrawFooter()
    {
        _footer.Draw(_contents, _data);
    }

    private void PrintParentRow(ParentRow<ParentType, ChildType> row, int y)
    {
        int x = 0;
        ParentType parentElement = row.GetElement();
        for (int i = 0; i < _columns.Count; i++)
        {
            ListColumn<ParentType, ChildType> column = _columns[i];
            _contents.Print(x, y, column.GetParentContent(parentElement));

            if (i < _columns.Count - 1)
                _contents.Print(x + column.Width, y, $"{(char)179}");

            x += column.Width + 1;
        }
        if (DisplaysChildRows(row))
        {
            if (row.IsExpanded)
                _selectorSurface.Print(0, y, "-");
            else
                _selectorSurface.Print(0, y, "+");
        }
    }

    private void PrintChildRow(ChildRow<ChildType> row, int y, string prefix = "")
    {
        int x = 0;

        ChildType childElement = row.GetElement();

        if (prefix != "")
        {
            _contents.Print(0, y, prefix);
            x += 2;
        }

        for (int i = 0; i < _columns.Count; i++)
        {
            ListColumn<ParentType, ChildType> column = _columns[i];
            int colWidth = column.Width - (i == 0 && prefix != "" ? 2 : 0);

            _contents.Print(x, y, column.GetChildContent(childElement));

            if (i < _columns.Count - 1)
            {
                _contents.Print(x + colWidth, y, $"{(char)179}");
            }

            x += colWidth + 1;

        }
    }
}
