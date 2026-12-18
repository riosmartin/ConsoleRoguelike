using ConsoleRoguelike.Demo.Inhabitants.MapBoards;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Maps;
using SadConsole.Input;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.MapBoards;

/// <summary>
/// The whole city at a reduced size, with its places numbered and their legend. It only reads the tiles, so what the players
/// have seen of the map stays as it was.
/// </summary>
public class MapBoardScreen : MarginContainer, TopLevelScreen
{
    public delegate void OnCloseSignalEvent();
    public event OnCloseSignalEvent OnCloseSignal;

    //A tile takes 5x10 pixels instead of 8x16, so the 128x64 of the city are 80x40 cells of text.
    private static readonly Point _tileSize = new Point(5, 10);
    private static readonly Point _mapPosition = new Point(2, 1);
    private static readonly Point _mapArea = new Point(80, 40);
    private static readonly Point _legendPosition = new Point(90, 4);

    private readonly ScreenSurface _tilesScreen;
    private readonly ScreenSurface _numbersScreen;
    private readonly ControlHost _controls;

    public MapBoard MapBoard { get; private set; }

    public MapBoardScreen() : base(GameTexts.Instance.Get("ui-map-board-title"), new ScreenSurface(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2))
    {
        UseMouse = true;
        ContainedScreen.UseMouse = true;

        _tilesScreen = new ScreenSurface(_mapArea.X * ContainedScreen.FontSize.X / _tileSize.X, _mapArea.Y * ContainedScreen.FontSize.Y / _tileSize.Y);
        _tilesScreen.FontSize = _tileSize;
        _tilesScreen.UsePixelPositioning = true;
        _tilesScreen.Position = _mapPosition * ContainedScreen.FontSize;
        _tilesScreen.UseMouse = false;

        _numbersScreen = new ScreenSurface(_mapArea.X, _mapArea.Y);
        _numbersScreen.Position = _mapPosition;
        _numbersScreen.UseMouse = false;

        ContainedScreen.Children.Add(_tilesScreen);
        ContainedScreen.Children.Add(_numbersScreen);

        _controls = new ControlHost();
        ContainedScreen.SadComponents.Add(_controls);
        ButtonBox back = new ButtonBox(24, 3) { Text = GameTexts.Instance.Get("menu-back"), Position = (_legendPosition.X, ContainedScreen.Height - 5) };
        back.Click += (_, _) => Close();
        _controls.Add(back);
    }

    public void SetMapBoard(MapBoard mapBoard, TileMap map)
    {
        MapBoard = mapBoard;
        DrawTiles(map);
        DrawPlaces(map);
    }

    private void DrawTiles(TileMap map)
    {
        _tilesScreen.Clear();
        for (int x = 0; x < Math.Min(map.Width, _tilesScreen.Width); x++)
        {
            for (int y = 0; y < Math.Min(map.Height, _tilesScreen.Height); y++)
            {
                Point position = new Point(x, y);
                GameIdentities.Instance.TileIdentityProvider.Get(map.GetTile(position)).GetGlyph(0).CopyAppearanceTo(_tilesScreen.Surface[position]);
            }
        }
        _tilesScreen.IsDirty = true;
    }

    private void DrawPlaces(TileMap map)
    {
        _numbersScreen.Clear();
        int row = _legendPosition.Y;
        foreach (CityPlace place in Enum.GetValues<CityPlace>())
        {
            string number = $"{(int)place + 1}";
            foreach (Point position in Lindernix.BoardPlaces[place])
            {
                //Dividing Points rounds, and the number has to start in the cell where its tile is.
                Point cell = new Point(position.X * _tileSize.X / _numbersScreen.FontSize.X, position.Y * _tileSize.Y / _numbersScreen.FontSize.Y);
                _numbersScreen.Print(cell.X, cell.Y, number, Color.Black, Color.AnsiYellowBright);
            }

            ContainedScreen.Print(_legendPosition.X, row, number.PadLeft(2), Color.Black, Color.AnsiYellowBright);
            string name = GameIdentities.Instance.CityPlaceIdentityProvider.Get(place).Text;
            Premises premises = map.Premises.SingleOrDefault(x => x.Place == place.ToString());
            if (premises is not null)
                name += " (" + GameTexts.Instance.Get(premises.AlwaysOpen ? "ui-shop-hours-always" : "ui-shop-hours") + ")";
            ContainedScreen.Print(_legendPosition.X + 4, row, name, Color.White);
            row += 2;
        }
        _numbersScreen.IsDirty = true;
    }

    private void Close()
    {
        OnCloseSignal?.Invoke();
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (!keyboard.IsKeyPressed(Keys.Escape))
            return false;

        Close();
        return true;
    }
}
