using ConsoleRoguelike.Application.Screens.Lists;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Screens.Lists;

[Collection(SadConsoleCollection.Name)]
public class ListScreenTests
{
    private readonly List<(List<TestListParent> Parents, List<string> Children)> _selections = new List<(List<TestListParent>, List<string>)>();
    private readonly TestListFooter _footer = new TestListFooter();

    private ListScreen<TestListParent, string> Create(int height = 10, bool expandSingleItem = true, params TestListParent[] data)
    {
        HeadlessGameHost.Start();
        ListScreen<TestListParent, string> list = new ListScreen<TestListParent, string>("LIST", 30, height, new List<ListColumn<TestListParent, string>> { new TestListColumn() }, new ListOptions(false, expandSingleItem), _footer);
        list.OnSelectedRowsUpdated += (parents, children) => _selections.Add((parents, children));
        list.SetData(data.ToList());
        return list;
    }

    private static List<string> Rows(ListScreen<TestListParent, string> list)
    {
        IScreenSurface contents = ListSurfaces.Contents(list);
        return Enumerable.Range(0, contents.Surface.Height)
                         .Select(y => new string(contents.Surface.GetString(0, y, contents.Surface.Width).Select(c => c >= 32 && c <= 126 ? c : ' ').ToArray()).Trim())
                         .ToList();
    }

    private static string Selector(ListScreen<TestListParent, string> list, int row)
    {
        return ((char)ListSurfaces.Selector(list).Surface[0, row].Glyph).ToString();
    }

    [Fact]
    public void Constructor_ColumnsWiderThanTheList_Throws()
    {
        HeadlessGameHost.Start();

        Assert.Throws<ArgumentException>(() => new ListScreen<TestListParent, string>("LIST", 10, 10, new List<ListColumn<TestListParent, string>> { new TestListColumn(20) }, new ListOptions()));
    }

    [Fact]
    public void Constructor_PrintsTheColumnHeaders()
    {
        ListScreen<TestListParent, string> list = Create();

        Assert.Contains("Name", ScreenText.Lines(list));
        Assert.Equal("LIST", list.Title);
    }

    [Fact]
    public void SetData_ShowsOneCollapsedRowPerParentAndDrawsTheFooter()
    {
        ListScreen<TestListParent, string> list = Create(10, true, new TestListParent("Swords", "Long", "Short"), new TestListParent("Axes", "Big"));

        List<string> rows = Rows(list);

        Assert.Equal("Swords", rows[0]);
        Assert.Equal("Axes", rows[1]);
        Assert.Equal("+", Selector(list, 0));
        Assert.Equal(2, _footer.Draws.Last().Count);
    }

    [Fact]
    public void TogglingAParent_ExpandsItsChildrenInOrder()
    {
        ListScreen<TestListParent, string> list = Create(10, true, new TestListParent("Swords", "Long", "Short", "Broad"), new TestListParent("Axes", "Big"));

        ListSurfaces.ToggleRow(list, 0);

        List<string> rows = Rows(list);
        Assert.Equal(new[] { "Swords", "Long", "Short", "Broad", "Axes" }, rows.Take(5).Select(x => x.TrimStart('-', ' ')));
        Assert.Equal("-", Selector(list, 0));
    }

    [Fact]
    public void TogglingAnExpandedParent_CollapsesIt()
    {
        ListScreen<TestListParent, string> list = Create(10, true, new TestListParent("Swords", "Long", "Short"), new TestListParent("Axes", "Big"));
        ListSurfaces.ToggleRow(list, 0);

        ListSurfaces.ToggleRow(list, 0);

        Assert.Equal(new[] { "Swords", "Axes" }, Rows(list).Take(2));
        Assert.Equal("+", Selector(list, 0));
    }

    [Fact]
    public void SingleChildParent_WithExpandSingleItemOff_CannotBeExpandedNorBreakTheOtherRows()
    {
        ListScreen<TestListParent, string> list = Create(10, false, new TestListParent("Lonely", "Only"), new TestListParent("Axes", "Big", "Small"));
        Assert.NotEqual("+", Selector(list, 0));

        ListSurfaces.ToggleRow(list, 0);
        ListSurfaces.ToggleRow(list, 0);

        list.ProcessNavigation(KeyboardInput.Press(Keys.W));
        list.ProcessNavigation(KeyboardInput.Press(Keys.Space));
        Assert.Empty(list.ExpandedParents);
        Assert.Equal(new[] { "Lonely", "Axes" }, Rows(list).Take(2));
    }

    [Fact]
    public void Keyboard_SelectsExpandsAndNavigatesGroups()
    {
        TestListParent swords = new TestListParent("Swords", "Long", "Short");
        ListScreen<TestListParent, string> list = Create(10, false, swords, new TestListParent("Axes", "Big", "Small"));

        list.ProcessNavigation(KeyboardInput.Press(Keys.S));
        Assert.Same(swords, Assert.Single(_selections.Last().Parents));
        list.ProcessNavigation(KeyboardInput.Press(Keys.Space));
        Assert.Same(swords, Assert.Single(list.ExpandedParents));
        list.ProcessNavigation(KeyboardInput.Press(Keys.D));
        Assert.Equal("Long", Assert.Single(_selections.Last().Children));
        list.ProcessNavigation(KeyboardInput.Press(Keys.A));
        Assert.Same(swords, Assert.Single(_selections.Last().Parents));
        list.ProcessNavigation(KeyboardInput.Press(Keys.A));
        Assert.Empty(list.ExpandedParents);
    }

    [Fact]
    public void ClickingARow_SelectsItAndReportsTheSelection()
    {
        TestListParent axes = new TestListParent("Axes", "Big");
        ListScreen<TestListParent, string> list = Create(10, true, new TestListParent("Swords", "Long", "Short"), axes);

        ListSurfaces.ClickRow(list, 1);

        Assert.Equal(new[] { axes }, _selections.Last().Parents);
        Assert.Empty(_selections.Last().Children);
    }

    [Fact]
    public void ClickingAnotherRow_MovesTheSingleSelection()
    {
        ListScreen<TestListParent, string> list = Create(10, true, new TestListParent("Swords", "Long", "Short"), new TestListParent("Axes", "Big"));
        ListSurfaces.ToggleRow(list, 0);
        ListSurfaces.ClickRow(list, 0);

        ListSurfaces.ClickRow(list, 2);

        Assert.Empty(_selections.Last().Parents);
        Assert.Equal(new[] { "Short" }, _selections.Last().Children);
    }

    [Fact]
    public void ClickingTheSelectedRow_UnselectsIt()
    {
        ListScreen<TestListParent, string> list = Create(10, true, new TestListParent("Swords", "Long"), new TestListParent("Axes", "Big"));
        ListSurfaces.ClickRow(list, 0);

        ListSurfaces.ClickRow(list, 0);

        Assert.Empty(_selections.Last().Parents);
        Assert.Empty(_selections.Last().Children);
    }

    [Fact]
    public void SelectedRow_IsShownWithInvertedColors()
    {
        ListScreen<TestListParent, string> list = Create(10, true, new TestListParent("Swords", "Long"), new TestListParent("Axes", "Big"));
        Color background = ListSurfaces.Contents(list).Surface[1, 0].Background;

        ListSurfaces.ClickRow(list, 0);

        Assert.NotEqual(background, ListSurfaces.Contents(list).Surface[1, 0].Background);
    }

    [Fact]
    public void CollapsingAParentWithASelectedChild_UnselectsTheChildren()
    {
        ListScreen<TestListParent, string> list = Create(10, true, new TestListParent("Swords", "Long", "Short"), new TestListParent("Axes", "Big"));
        ListSurfaces.ToggleRow(list, 0);
        ListSurfaces.ClickRow(list, 2);

        ListSurfaces.ToggleRow(list, 0);

        Assert.Empty(_selections.Last().Children);
        Assert.Empty(_selections.Last().Parents);
    }

    [Fact]
    public void ScrollDownAndUp_MoveTheVisibleRows()
    {
        TestListParent[] data = Enumerable.Range(0, 12).Select(x => new TestListParent($"Item{x}", "a", "b")).ToArray();
        ListScreen<TestListParent, string> list = Create(8, true, data);

        list.ScrollUp();
        Assert.Equal("Item0", Rows(list)[0]);

        list.ScrollDown();
        Assert.Equal("Item1", Rows(list)[0]);

        for (int i = 0; i < 20; i++)
        {
            list.ScrollDown();
        }
        Assert.Equal("Item7", Rows(list)[0]);

        list.ScrollUp();
        Assert.Equal("Item6", Rows(list)[0]);
    }

    [Fact]
    public void Scrollbar_FollowsTheVisibleRowsAndDisappearsWhenTheyFit()
    {
        ListScreen<TestListParent, string> list = Create(8, true,
            new TestListParent("Items", Enumerable.Range(0, 11).Select(i => $"Item{i}").ToArray()));
        int x = list.Width - 2;
        Assert.Equal(Color.Black, list.Surface[x, 3].Foreground);

        ListSurfaces.ToggleRow(list, 0);
        Assert.Equal(219, list.Surface[x, 3].Glyph);
        Assert.Equal(176, list.Surface[x, 7].Glyph);

        list.SelectVisibleRow(11);
        Assert.Equal(176, list.Surface[x, 3].Glyph);
        Assert.Equal(219, list.Surface[x, 7].Glyph);

        list.SelectVisibleRow(0);
        ListSurfaces.ToggleRow(list, 0);
        Assert.Equal(Color.Black, list.Surface[x, 3].Foreground);
        Assert.Equal(Color.Black, list.Surface[x, 7].Foreground);
    }

    [Fact]
    public void Scrollbar_DragsTheListWithoutChangingTheSelection()
    {
        TestListParent[] data = Enumerable.Range(0, 30).Select(i => new TestListParent($"Item{i}", "a")).ToArray();
        ListScreen<TestListParent, string> list = Create(8, true, data);
        list.SelectVisibleRow(0);
        int x = list.Width - 2;

        MouseInput.Drag(list, list, new Point(x, 3), new Point(x - 4, list.Height), () => Assert.Equal("Item25", Rows(list)[0]));
        Assert.Equal("Item25", Rows(list)[0]);
        Assert.Equal(0, list.SelectedRowIndex);
        MouseInput.Drag(list, list, new Point(x, 7), new Point(x, 3));
        Assert.Equal("Item0", Rows(list)[0]);

        MouseInput.Drag(list, list, new Point(x, 7), new Point(x, 7));
        Assert.Equal("Item25", Rows(list)[0]);
        Assert.Equal(0, list.SelectedRowIndex);

        // A press on the header must not start dragging when the pointer crosses the scrollbar.
        MouseInput.Drag(list, list, new Point(x, 1), new Point(x, 3));
        Assert.Equal("Item25", Rows(list)[0]);
    }

    [Fact]
    public void SelectRowAndUnselectRow_ChangeTheRowSelection()
    {
        ListScreen<TestListParent, string> list = Create(10, true, new TestListParent("Swords", "Long"));

        list.SelectRow(0);
        Assert.Throws<Exception>(() => list.SelectRow(0));

        list.UnselectRow(0);
        Assert.Throws<Exception>(() => list.UnselectRow(0));
    }

    [Fact]
    public void GetParentRowIndex_FindsTheParentOfAChildRow()
    {
        ListScreen<TestListParent, string> list = Create(10, true, new TestListParent("Swords", "Long"), new TestListParent("Axes", "Big", "Small"));
        ListSurfaces.ToggleRow(list, 1);

        Assert.Equal(1, list.GetParentRowIndex(3));
        Assert.Throws<Exception>(() => list.GetParentRowIndex(1));
    }

    [Fact]
    public void ClickingAnEmptyArea_SelectsNothing()
    {
        ListScreen<TestListParent, string> list = Create(10, true, new TestListParent("Swords", "Long"));

        ListSurfaces.ClickRow(list, 5);
        ListSurfaces.ToggleRow(list, 5);

        Assert.Empty(_selections);
    }

    [Fact]
    public void ClickingAVisibleRow_WhenScrolled_SelectsTheRowShownThere()
    {
        TestListParent[] data = Enumerable.Range(0, 12).Select(x => new TestListParent($"Item{x}", "a", "b")).ToArray();
        ListScreen<TestListParent, string> list = Create(8, true, data);
        list.ScrollDown();
        list.ScrollDown();

        ListSurfaces.ClickRow(list, 0);

        Assert.Same(data[2], Assert.Single(_selections.Last().Parents));
    }

    [Fact]
    public void TogglingAVisibleRow_WhenScrolled_ExpandsTheRowShownThere()
    {
        TestListParent[] data = Enumerable.Range(0, 12).Select(x => new TestListParent($"Item{x}", "a", "b")).ToArray();
        ListScreen<TestListParent, string> list = Create(8, true, data);
        list.ScrollDown();

        ListSurfaces.ToggleRow(list, 0);

        Assert.Equal(new[] { "Item1", "a", "b", "Item2" }, Rows(list).Take(4).Select(x => x.TrimStart('-', ' ')));
        Assert.Equal("-", Selector(list, 0));
    }

    [Fact]
    public void ClickingTheFooterRow_WhenScrolledToTheBottom_SelectsNothing()
    {
        TestListParent[] data = Enumerable.Range(0, 12).Select(x => new TestListParent($"Item{x}", "a", "b")).ToArray();
        ListScreen<TestListParent, string> list = Create(8, true, data);
        for (int i = 0; i < 20; i++)
        {
            list.ScrollDown();
        }
        int footerRow = ListSurfaces.Contents(list).Surface.Height - 1;

        ListSurfaces.ClickRow(list, footerRow);
        ListSurfaces.ToggleRow(list, footerRow);

        Assert.Empty(_selections);
    }

    [Fact]
    public void SetData_WithASelection_ClearsItAndNotifies()
    {
        TestListParent swords = new TestListParent("Swords", "Long", "Short");
        ListScreen<TestListParent, string> list = Create(10, true, swords);
        list.SelectVisibleRow(0);

        list.SetData(new List<TestListParent> { swords });

        Assert.Equal(-1, list.SelectedRowIndex);
        Assert.Empty(_selections.Last().Parents);
        Assert.Empty(_selections.Last().Children);
    }
}
