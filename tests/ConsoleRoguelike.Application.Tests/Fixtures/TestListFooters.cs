using ConsoleRoguelike.Application.Screens.Lists;

namespace ConsoleRoguelike.Application.Tests.Fixtures;

/// <summary>
/// A list footer that records the data it was asked to draw.
/// </summary>
public class TestListFooter : ListFooter<TestListParent>
{
    public List<List<TestListParent>> Draws { get; } = new List<List<TestListParent>>();

    public void Draw(ScreenSurface contents, List<TestListParent> data)
    {
        Draws.Add(data);
        contents.Print(0, contents.Height - 1, $"Footer {data.Count}");
    }
}
