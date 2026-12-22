using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.Application.Shared;
using ConsoleRoguelike.GameRules.Shared;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;
using SadConsole.Quick;
using SadConsole.UI;

namespace ConsoleRoguelike.Application.Screens.Lists.Details;

public class ListDetailsScreen<ParentType, ChildType> : MarginContainer
{
    private readonly List<ElementDetailsWriter<ParentType>> _parentDetailsWriters;
    private readonly List<ElementDetailsWriter<ChildType>> _childDetailsWriters;
    private readonly List<MultiSelectionDetailsWriter<ParentType, ChildType>> _multiSelectionWriters;
    private readonly NullDetailsWriter _nullDetailsWriter;
    private readonly ControlHost _controls;
    private readonly DetailsWriterContext _context;
    private readonly Func<ParentType, object> _parentKey;
    private readonly Func<ChildType, object> _childKey;
    private enum SelectionKind { None, Parent, Child, Multiple }

    private SelectionKind _selectionKind;
    private object[] _selection = Array.Empty<object>();
    private int _currentRow;
    private int _topRow;

    public ListDetailsScreen(int width,
                             int height,
                             List<ElementDetailsWriter<ParentType>> parentDetailsWriters,
                             List<ElementDetailsWriter<ChildType>> childDetailsWriters,
                             List<MultiSelectionDetailsWriter<ParentType, ChildType>> multiSelectionWriters,
                             NullDetailsWriter nullDetailsWriter,
                             PlayerCharacter hero,
                             World world,
                             Func<ParentType, object> parentKey = null,
                             Func<ChildType, object> childKey = null) : base(GameTexts.Instance.Get("ui-details-title"), new ScreenSurface(width, height))
    {
        _context = new DetailsWriterContext(hero, world);
        _parentDetailsWriters = parentDetailsWriters;
        _childDetailsWriters = childDetailsWriters;
        _multiSelectionWriters = multiSelectionWriters;
        _nullDetailsWriter = nullDetailsWriter;
        _parentKey = parentKey;
        _childKey = childKey ?? (child => child is Entity entity ? entity.Id : child);

        _controls = new();
        ContainedScreen.SadComponents.Add(_controls);

        FocusOnMouseClick = false;
        ContainedScreen.FocusOnMouseClick = false;
        UseMouse = true;
        ContainedScreen.UseMouse = true;
        this.WithMouse(ScrollFromMouse);
        ContainedScreen.WithMouse(ScrollFromMouse);
    }


    private void ClearDetails(SelectionKind kind, object[] selection)
    {
        if (_selectionKind != kind || !_selection.SequenceEqual(selection))
            _topRow = 0;
        _selectionKind = kind;
        _selection = selection;
        _controls.Clear();
        ContainedScreen.Clear();
        _currentRow = 1;
    }

    private IEnumerable<object> ParentKeys(ParentType parent)
    {
        if (_parentKey is not null)
            return new[] { _parentKey(parent) };
        if (parent is Parent<ChildType> group && group.Children.Count > 0)
            return group.Children.Select(_childKey);
        return new object[] { parent };
    }

    private void FinishDetails()
    {
        int contentHeight = Math.Max(_currentRow, _controls.Select(control => control.Position.Y + control.Height).DefaultIfEmpty(0).Max());
        int height = ContainedScreen.ViewHeight;
        int width = ContainedScreen.ViewWidth;
        int bufferHeight = Math.Max(height, contentHeight);
        if (ContainedScreen.Height != bufferHeight)
            ContainedScreen.Resize(width, height, width, bufferHeight, false);
        ScrollTo(_topRow);
    }

    private bool ScrollFromMouse(IScreenObject _, MouseScreenObjectState state)
    {
        if (!state.IsOnScreenObject || state.Mouse.ScrollWheelValueChange == 0)
            return false;

        // SadConsole reports the previous wheel value minus the current one.
        ScrollTo(_topRow + Math.Sign(state.Mouse.ScrollWheelValueChange));
        return true;
    }

    private void ScrollTo(int row)
    {
        int height = ContainedScreen.ViewHeight;
        int totalHeight = ContainedScreen.Height;
        int maximum = totalHeight - height;
        _topRow = Math.Clamp(row, 0, maximum);
        ContainedScreen.ViewPosition = new Point(0, _topRow);
        ContainedScreen.IsDirty = true;
        _controls.ForceRedrawAllControls();

        SetScrollbar(_topRow, height, totalHeight);
    }

    public void PrintNullSelection()
    {
        ClearDetails(SelectionKind.None, Array.Empty<object>());
        if (_nullDetailsWriter is not null)
            _nullDetailsWriter?.Write(ref _currentRow, _controls);
        else
            ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-details-nothing"), new Point(1, 1), Color.AnsiWhite, _controls);
        FinishDetails();
    }

    public void PrintMultiselection(List<ParentType> parents, List<ChildType> children)
    {
        ClearDetails(SelectionKind.Multiple, parents.SelectMany(ParentKeys).Concat(children.Select(_childKey)).ToArray());
        foreach (MultiSelectionDetailsWriter<ParentType, ChildType> writer in _multiSelectionWriters)
        {
            writer.Write(parents, children, ref _currentRow, _controls, ContainedScreen);
        }
        FinishDetails();
    }

    public void PrintChild(ChildType child)
    {
        ClearDetails(SelectionKind.Child, new[] { _childKey(child) });
        foreach (ElementDetailsWriter<ChildType> writer in _childDetailsWriters)
        {
            writer.Write(child, _context, ref _currentRow, _controls, ContainedScreen);
        }
        FinishDetails();
    }

    public void PrintParent(ParentType parent)
    {
        ClearDetails(SelectionKind.Parent, ParentKeys(parent).ToArray());
        foreach (ElementDetailsWriter<ParentType> writer in _parentDetailsWriters)
        {
            writer.Write(parent, _context, ref _currentRow, _controls, ContainedScreen);
        }
        FinishDetails();
    }

}
