using ConsoleRoguelike.Application.Screens.Lists;

namespace ConsoleRoguelike.Application.Tests.Fixtures;

/// <summary>
/// A list column that shows the parent's name and the child string.
/// </summary>
public class TestListColumn : ListColumn<TestListParent, string>
{
    public int Width { get; }

    public TestListColumn(int width = 20)
    {
        Width = width;
    }

    public ColoredString GetHeader()
    {
        return new ColoredString("Name");
    }

    public ColoredString GetParentContent(TestListParent parent)
    {
        return new ColoredString(parent.Name);
    }

    public ColoredString GetChildContent(string child)
    {
        return new ColoredString(child);
    }
}
