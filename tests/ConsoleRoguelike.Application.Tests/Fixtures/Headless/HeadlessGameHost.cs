using ConsoleRoguelike.Application.Screens;
using SadConsole.Input;
using SadConsole.Renderers;

namespace ConsoleRoguelike.Application.Tests.Fixtures.Headless;

/// <summary>
/// A SadConsole <see cref="GameHost"/> without window nor graphics device. It loads the game's real font
/// (only the image size is read), renders nothing and reads the keyboard from <see cref="Keyboard"/>,
/// so screens, states and presenters can be created and driven in tests.
/// The mouse is read from <see cref="MouseState"/>.
/// <see cref="GameHost.Instance"/> is global, so there is a single host for the whole test run (see <see cref="Start"/>).
/// </summary>
public class HeadlessGameHost : GameHost
{
    private static readonly object StartLock = new object();
    private static HeadlessGameHost _instance;

    public TestKeyboardState KeyboardState { get; } = new TestKeyboardState();
    public TestMouseState MouseState { get; } = new TestMouseState();

    private HeadlessGameHost(string fontPath)
    {
        Instance = this;
        DefaultFont = LoadFont(fontPath);
        DefaultFontSize = IFont.Sizes.One;

        //Named colours used in markup such as [c:r f:AnsiYellowBright], as the real host registers them at startup.
        LoadMappedColors();

        //The window is "rendered" 1:1, so mouse pixel positions map directly to screen pixels.
        Point windowSize = new Point(RootScreen.ScreenSize.X * DefaultFont.GlyphWidth, RootScreen.ScreenSize.Y * DefaultFont.GlyphHeight);
        Settings.Rendering.RenderWidth = windowSize.X;
        Settings.Rendering.RenderHeight = windowSize.Y;
        Settings.Rendering.RenderRect = new Rectangle(0, 0, windowSize.X, windowSize.Y);
        Settings.Rendering.RenderScale = (1f, 1f);
    }

    public static HeadlessGameHost Start()
    {
        lock (StartLock)
        {
            _instance ??= new HeadlessGameHost(Path.Combine(AppContext.BaseDirectory, "Fonts", "DefaultFont.font"));
            return _instance;
        }
    }

    public override IRenderer GetRenderer(string name)
    {
        return new TestRenderer();
    }

    public override IRenderStep GetRendererStep(string name)
    {
        return new TestRenderStep();
    }

    public override ITexture CreateTexture(int width, int height)
    {
        return new TestTexture(string.Empty, width, height);
    }

    public override ITexture GetTexture(Stream textureStream)
    {
        return new TestTexture(string.Empty, 1, 1);
    }

    public override ITexture GetTexture(string resourcePath)
    {
        //A PNG stores its width and height as big-endian integers at bytes 16-23.
        using FileStream stream = File.OpenRead(resourcePath);
        byte[] header = new byte[24];
        stream.Read(header, 0, header.Length);
        int width = (header[16] << 24) | (header[17] << 16) | (header[18] << 8) | header[19];
        int height = (header[20] << 24) | (header[21] << 16) | (header[22] << 8) | header[23];
        return new TestTexture(resourcePath, width, height);
    }

    public override IKeyboardState GetKeyboardState()
    {
        return KeyboardState;
    }

    public override IMouseState GetMouseState()
    {
        return MouseState;
    }

    public override void ResizeWindow(int width, int height, bool resizeOutputSurface = false)
    {

    }

    public override void Run()
    {

    }
}
