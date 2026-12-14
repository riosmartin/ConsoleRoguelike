using ConsoleRoguelike.Application.Screens.Utils;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Worlds;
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
    private int _currentRow;

    public ListDetailsScreen(int width,
                             int height,
                             List<ElementDetailsWriter<ParentType>> parentDetailsWriters,
                             List<ElementDetailsWriter<ChildType>> childDetailsWriters,
                             List<MultiSelectionDetailsWriter<ParentType, ChildType>> multiSelectionWriters,
                             NullDetailsWriter nullDetailsWriter,
                             PlayerCharacter hero,
                             World world) : base(GameTexts.Instance.Get("ui-details-title"), new ScreenSurface(width, height))
    {
        _context = new DetailsWriterContext(hero, world);
        _parentDetailsWriters = parentDetailsWriters;
        _childDetailsWriters = childDetailsWriters;
        _multiSelectionWriters = multiSelectionWriters;
        _nullDetailsWriter = nullDetailsWriter;

        _controls = new();
        ContainedScreen.SadComponents.Add(_controls);

        ContainedScreen.UseMouse = false;
        UseMouse = false;
    }


    private void ClearDetails()
    {
        _controls.Clear();
        ContainedScreen.Clear();
        _currentRow = 1;
    }

    public void PrintNullSelection()
    {
        ClearDetails();
        if (_nullDetailsWriter is not null)
            _nullDetailsWriter?.Write(ref _currentRow, _controls);
        else
            ListDetailsWriterUtils.CreateDefaultLabel(GameTexts.Instance.Get("ui-details-nothing"), new Point(1, 1), Color.AnsiWhite, _controls);
    }

    public void PrintMultiselection(List<ParentType> parents, List<ChildType> children)
    {
        ClearDetails();
        foreach (MultiSelectionDetailsWriter<ParentType, ChildType> writer in _multiSelectionWriters)
        {
            writer.Write(parents, children, ref _currentRow, _controls, ContainedScreen);
        }
    }

    public void PrintChild(ChildType child)
    {
        ClearDetails();
        foreach (ElementDetailsWriter<ChildType> writer in _childDetailsWriters)
        {
            writer.Write(child, _context, ref _currentRow, _controls, ContainedScreen);
        }
    }

    public void PrintParent(ParentType parent)
    {
        ClearDetails();
        foreach (ElementDetailsWriter<ParentType> writer in _parentDetailsWriters)
        {
            writer.Write(parent, _context, ref _currentRow, _controls, ContainedScreen);
        }
    }

}