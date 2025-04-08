namespace ConsoleRoguelike.Application.Screens;

public class MarginContainer : ScreenSurface
{
    public string Title { get; private set; }
    public ScreenSurface ContainedScreen { get; private set; }
    public MarginContainer(string title, ScreenSurface containedScreen) : base(containedScreen.Width + 4, containedScreen.Height + 2)
    {
        SetTitle(title);
        ContainedScreen = containedScreen ?? throw new ArgumentNullException(nameof(containedScreen));
        containedScreen.Position = new Point(2, 1);
        Children.Add(containedScreen);
    }

    public void SetTitle(string title)
    {
        Title = title;
        DrawBorder();
    }

    private void DrawBorder()
    {
        ColoredGlyph topLeftCornerGlyph = new ColoredGlyph(Color.White, Color.Transparent, 201);
        ColoredGlyph topRightCornerGlyph = new ColoredGlyph(Color.White, Color.Transparent, 187);
        ColoredGlyph bottomLeftCornerGlyph = new ColoredGlyph(Color.White, Color.Transparent, 200);
        ColoredGlyph bottomRightCornerGlyph = new ColoredGlyph(Color.White, Color.Transparent, 188);
        ColoredGlyph horizontalLineGlyph = new ColoredGlyph(Color.White, Color.Transparent, 205);
        ColoredGlyph verticalLineGlyph = new ColoredGlyph(Color.White, Color.Transparent, 186);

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

        if (fullTitle.Length > 0)
            this.Print(Width / 2 - fullTitle.Length / 2, 0, fullTitle);
    }
}