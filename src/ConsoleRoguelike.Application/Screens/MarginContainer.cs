namespace ConsoleRoguelike.Application.Screens;

public class MarginContainer : ScreenSurface
{
    public string Title { get; private set; }
    public string Clock { get; private set; }
    public ScreenSurface ContainedScreen { get; private set; }
    private (int Top, int Visible, int Total, int StartRow)? _scrollbar;
    public MarginContainer(string title, ScreenSurface containedScreen) : base(GetContainedScreen(containedScreen).Width + 4, containedScreen.Height + 2)
    {
        SetTitle(title);
        ContainedScreen = containedScreen;
        containedScreen.Position = new Point(2, 1);
        containedScreen.Focused += OnContainedScreenFocused;
        Children.Add(containedScreen);
    }

    //Clicking a control (a text field, a button) focuses the surface holding it, but the keys are handled by the screens around it:
    //the outermost container gets the focus back, so its keys keep working.
    private void OnContainedScreenFocused(object sender, EventArgs args)
    {
        IScreenObject keyHandler = this;
        for (IScreenObject parent = Parent; parent is not null; parent = parent.Parent)
        {
            if (parent is MarginContainer)
                keyHandler = parent;
        }
        keyHandler.IsFocused = true;
    }

    //Validates the contained screen before the base constructor reads its size.
    private static ScreenSurface GetContainedScreen(ScreenSurface containedScreen)
    {
        return containedScreen ?? throw new ArgumentNullException(nameof(containedScreen));
    }

    public void SetTitle(string title)
    {
        Title = title;
        DrawBorder();
    }

    public void SetClock(string clock)
    {
        if (Width < 12 || Clock == clock)
            return;
        bool redraw = Clock is null || clock is null;
        Clock = clock;
        if (redraw)
            DrawBorder();
        else
            PrintClock();
    }

    private void PrintClock()
    {
        if (Clock is not null)
            this.Print(Width - 10, 0, $"µ {Clock} Æ", Color.White, Color.Black);
    }

    public void SetScrollbar(int topRow, int visibleRows, int totalRows, int startRow = 1)
    {
        var scrollbar = (topRow, visibleRows, totalRows, startRow);
        if (_scrollbar == scrollbar)
            return;

        _scrollbar = scrollbar;
        DrawScrollbar();
    }

    private void DrawScrollbar()
    {
        if (_scrollbar is not { } scrollbar || scrollbar.Visible <= 0)
            return;

        int height = scrollbar.Visible;
        int maximum = Math.Max(0, scrollbar.Total - height);
        int thumbHeight = maximum == 0 ? height : Math.Max(1, height * height / scrollbar.Total);
        int thumbTop = maximum == 0 ? 0 : scrollbar.Top * (height - thumbHeight) / maximum;

        // Use the right margin to keep the contents at their full width.
        for (int y = 0; y < height; y++)
        {
            bool thumb = y >= thumbTop && y < thumbTop + thumbHeight;
            this.SetCellAppearance(Width - 2, scrollbar.StartRow + y, new ColoredGlyph(maximum == 0 ? Color.Black : thumb ? Color.White : Color.Gray,
                Color.Black, maximum == 0 ? 178 : thumb ? 219 : 176));
        }
    }

    private void DrawBorder()
    {
        ColoredGlyph topLeftCornerGlyph = new ColoredGlyph(Color.White, Color.Black, 201);
        ColoredGlyph topRightCornerGlyph = new ColoredGlyph(Color.White, Color.Black, 187);
        ColoredGlyph bottomLeftCornerGlyph = new ColoredGlyph(Color.White, Color.Black, 200);
        ColoredGlyph bottomRightCornerGlyph = new ColoredGlyph(Color.White, Color.Black, 188);
        ColoredGlyph horizontalLineGlyph = new ColoredGlyph(Color.White, Color.Black, 205);
        ColoredGlyph verticalLineGlyph = new ColoredGlyph(Color.White, Color.Black, 186);
        ColoredGlyph blackBackgroundGlyph = new ColoredGlyph(Color.Black, Color.Black, 178);

        this.Fill(blackBackgroundGlyph);

        this.SetCellAppearance(0, 0, topLeftCornerGlyph);
        this.SetCellAppearance(Width - 1, 0, topRightCornerGlyph);
        this.SetCellAppearance(0, Height - 1, bottomLeftCornerGlyph);
        this.SetCellAppearance(Width - 1, Height - 1, bottomRightCornerGlyph);

        for (int i = 1; i < Width - 1; i++)
        {
            this.SetCellAppearance(i, 0, horizontalLineGlyph);
            this.SetCellAppearance(i, Height - 1, horizontalLineGlyph);
        }

        for (int i = 1; i < Height - 1; i++)
        {
            this.SetCellAppearance(0, i, verticalLineGlyph);
            this.SetCellAppearance(Width - 1, i, verticalLineGlyph);
        }

        string fullTitle = Title.Length == 0 ? string.Empty : $"µ {Title} Æ";

        int titleWidth = Clock is null ? Width - 2 : Width - 12;
        if (fullTitle.Length > 0 && titleWidth > 0)
        {
            fullTitle = fullTitle[..Math.Min(fullTitle.Length, titleWidth)];
            this.Print(1 + (titleWidth - fullTitle.Length) / 2, 0, fullTitle);
        }
        PrintClock();
        DrawScrollbar();
    }
}
