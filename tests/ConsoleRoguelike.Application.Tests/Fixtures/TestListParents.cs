using ConsoleRoguelike.Application.Shared;

namespace ConsoleRoguelike.Application.Tests.Fixtures;

/// <summary>
/// A list parent whose children are plain strings, for testing the list framework without game content.
/// </summary>
public class TestListParent : Parent<string>
{
    public string Name { get; }
    public List<string> Children { get; }

    public TestListParent(string name, params string[] children)
    {
        Name = name;
        Children = children.ToList();
    }
}
