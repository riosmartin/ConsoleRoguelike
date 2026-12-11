using SadConsole;

namespace ConsoleRoguelike.Application.Tests.Fixtures.Headless;

/// <summary>
/// Texture with a size but no pixels: enough for SadConsole to compute font glyph rectangles without a graphics device.
/// </summary>
public class TestTexture : ITexture
{
    public string ResourcePath { get; set; }
    public int Width { get; }
    public int Height { get; }
    public int Size => Width * Height;

    public TestTexture(string resourcePath, int width, int height)
    {
        ResourcePath = resourcePath;
        Width = width;
        Height = height;
    }

    public Color GetPixel(Point position)
    {
        return Color.Transparent;
    }

    public Color GetPixel(int index)
    {
        return Color.Transparent;
    }

    public Color[] GetPixels()
    {
        return new Color[Size];
    }

    public void SetPixel(Point position, Color color)
    {

    }

    public void SetPixel(int index, Color color)
    {

    }

    public void SetPixels(Color[] colors)
    {

    }

    public void SetPixels(ReadOnlySpan<Color> colors)
    {

    }

    public ICellSurface ToSurface(TextureConvertMode mode, int surfaceWidth, int surfaceHeight, TextureConvertBackgroundStyle backgroundStyle = TextureConvertBackgroundStyle.Pixel, TextureConvertForegroundStyle foregroundStyle = TextureConvertForegroundStyle.Block, Color[] cachedColorArray = null, ICellSurface cachedSurface = null)
    {
        throw new NotSupportedException("Headless textures have no pixels");
    }

    public void Dispose()
    {

    }
}
