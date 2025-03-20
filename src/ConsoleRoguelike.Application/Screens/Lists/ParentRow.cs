namespace ConsoleRoguelike.Application.Screens.Lists;

public class ParentRow<SelfType, ChildType> : ListRow
{
    private readonly SelfType _element;
    private readonly List<ChildType> _children;
    public bool IsExpanded { get; private set; }

    public ParentRow(SelfType element, List<ChildType> children)
    {
        _element = element;
        _children = children;
    }

    public int Count => _children.Count;

    public SelfType GetElement()
    {
        return _element;
    }

    public List<ChildType> GetChildren()
    {
        return new List<ChildType>(_children);
    }

    public void Expand()
    {
        IsExpanded = true;
    }

    public void Collapse()
    {
        IsExpanded = false;
    }
}