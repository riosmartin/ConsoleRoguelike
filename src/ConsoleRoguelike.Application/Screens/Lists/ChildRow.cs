namespace ConsoleRoguelike.Application.Screens.Lists;

public class ChildRow<ElementType> : ListRow
{
    private readonly ElementType _element;

    public ChildRow(ElementType element)
    {
        _element = element;
    }

    public ElementType GetElement()
    {
        return _element;
    }
}