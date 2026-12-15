using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Inhabitants.MapBoards;
using ConsoleRoguelike.Demo.Worlds;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Screens.MapBoards;

[Collection(SadConsoleCollection.Name)]
public class MapBoardScreenTests
{
    private readonly MapBoard _board = new MapBoard(Guid.NewGuid());
    private readonly World _world;
    private readonly RootScreen _root;

    public MapBoardScreenTests()
    {
        _world = new TestWorldBuilder().WithSize(128, 64).WithInhabitant(_board, new Point(6, 5)).WithTile(new Point(120, 60), Tile.Water).Build();
        _root = GameScreens.Create(_world);
    }

    private List<TileVisibility> Fog()
    {
        return new Rectangle(0, 0, 128, 64).Positions().Select(_world.CurrentMap.GetVisibility).ToList();
    }

    [Fact]
    public void Open_DrawsTheWholeCityAndLeavesTheFogAsItWas()
    {
        List<TileVisibility> fog = Fog();

        _root.OpenMapBoardScreen(_board);

        IScreenSurface tiles = _root.MapBoardScreen.ContainedScreen.Children.OfType<IScreenSurface>().First();
        Assert.Equal((128, 64), (tiles.Surface.Width, tiles.Surface.Height));
        Assert.Equal((int)Identities.TileIdentityProvider.Get(Tile.Water).GetGlyph(0).Glyph, tiles.Surface[120, 60].Glyph);
        Assert.Equal(fog, Fog());
    }

    [Fact]
    public void Open_FitsInTheScreen()
    {
        _root.OpenMapBoardScreen(_board);
        ScreenSurface contents = _root.MapBoardScreen.ContainedScreen;
        ScreenSurface tiles = contents.Children.OfType<ScreenSurface>().First();

        Assert.True(tiles.Position.X + tiles.Width * tiles.FontSize.X <= contents.Width * contents.FontSize.X);
        Assert.True(tiles.Position.Y + tiles.Height * tiles.FontSize.Y <= contents.Height * contents.FontSize.Y);
    }

    [Fact]
    public void Open_ListsEveryNumberedPlace()
    {
        _root.OpenMapBoardScreen(_board);

        List<string> lines = ScreenText.Lines(_root.MapBoardScreen);
        foreach (CityPlace place in Enum.GetValues<CityPlace>())
        {
            string name = Identities.CityPlaceIdentityProvider.Get(place).Text;
            Assert.Contains(lines, x => x.Contains($"{(int)place + 1}  {name}"));
        }
        Assert.Contains(lines, x => x.Contains("Map of Lindernix"));
    }

    [Fact]
    public void Open_WritesTheNumberOfEveryPlaceOnTheMap()
    {
        _root.OpenMapBoardScreen(_board);

        IScreenSurface numbers = _root.MapBoardScreen.ContainedScreen.Children.OfType<IScreenSurface>().ElementAt(1);
        foreach (CityPlace place in Enum.GetValues<CityPlace>())
        {
            string number = $"{(int)place + 1}";
            foreach (Point position in Lindernix.BoardPlaces[place])
            {
                Assert.Equal(number, numbers.Surface.GetString(position.X * 5 / 8, position.Y * 10 / 16, number.Length));
            }
        }
    }

    [Fact]
    public void Escape_GoesBackToTheMap()
    {
        _root.OpenMapBoardScreen(_board);

        GameScreens.Press(_root, Keys.Escape);

        Assert.Same(_root.MainScreen, _root.ActiveScreen);
    }

    [Fact]
    public void BoardLeftInAnotherMap_TheScreenCloses()
    {
        _root.OpenMapBoardScreen(_board);
        _world.CurrentMap.RemoveInhabitant(_board);

        _root.OnWorldUpdated();

        Assert.Same(_root.MainScreen, _root.ActiveScreen);
    }

    private static Application.Presentation.Identities.GameIdentities Identities => Application.Presentation.Identities.GameIdentities.Instance;
}
