using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.Multiplayer.Saves;
using ConsoleRoguelike.Application.Screens.Utils;
using SadConsole.Input;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Menus;

/// <summary>
/// The saves, newest first, with their date and players. A single-player save is played alone again; any other is hosted on the port,
/// and its players join to get their characters back.
/// </summary>
public class LoadGameScreen : BaseMenuScreen
{
    private const int ListTop = 1;
    private const int ShownSaves = 20;

    public delegate void OnLoadSignalEvent(SaveGameInfo save, int port);
    public delegate void OnBackSignalEvent();
    public event OnLoadSignalEvent OnLoadSignal;
    public event OnBackSignalEvent OnBackSignal;

    private readonly ScreenSurface _listSurface;
    private List<SaveGameInfo> _saves = new List<SaveGameInfo>();
    private int _selected;
    private int _firstVisible;

    public TextBox PortField { get; }
    public IReadOnlyList<SaveGameInfo> Saves => _saves;
    public SaveGameInfo SelectedSave => _saves.Count == 0 ? null : _saves[_selected];

    public LoadGameScreen() : base(GameTexts.Instance.Get("menu-load-title"))
    {
        _listSurface = new ScreenSurface(ContainedScreen.Width - 8, ShownSaves + 2);
        _listSurface.Position = new Point(4, ListTop);
        _listSurface.UseMouse = false;
        ContainedScreen.Children.Add(_listSurface);

        int y = ListTop + ShownSaves + 4;
        PortField = AddTextField(GameTexts.Instance.Get("menu-port"), y, OnlineGame.DefaultPort.ToString(), 5);
        AddLabel(GameTexts.Instance.Get("menu-load-port-note"), y + 1, Color.Gray);
        AddButton(GameTexts.Instance.Get("menu-load-confirm"), y + 3, Load);
        AddButton(GameTexts.Instance.Get("menu-back"), y + 7, Back);
        Draw();
    }

    /// <summary>
    /// Shows these saves, with the newest one selected.
    /// </summary>
    public void SetSaves(List<SaveGameInfo> saves)
    {
        _saves = saves ?? throw new ArgumentNullException(nameof(saves));
        _selected = 0;
        _firstVisible = 0;
        SetStatus(string.Empty, Color.White);
        Draw();
    }

    private void Draw()
    {
        _listSurface.Clear();
        int first = _firstVisible = ScrollViewport.ClampTop(_firstVisible, ShownSaves, _saves.Count);
        SetScrollbar(first, ShownSaves, _saves.Count, ScrollTo, ContainedScreen.Position.Y + _listSurface.Position.Y);
        if (_saves.Count == 0)
        {
            _listSurface.Print(0, 0, GameTexts.Instance.Get("menu-load-no-saves"), Color.Gray);
            return;
        }

        for (int i = 0; i < Math.Min(ShownSaves, _saves.Count - first); i++)
        {
            SaveGameInfo save = _saves[first + i];
            bool selected = first + i == _selected;
            Color color = selected ? Color.White : Color.Gray;
            string players = save.SinglePlayer ? GameTexts.Instance.Get("menu-load-single-player") : string.Join(", ", save.Players);
            _listSurface.Print(0, i, selected ? ">" : " ", color);
            _listSurface.Print(2, i, Fit(save.Name, 42), color);
            _listSurface.Print(45, i, save.SavedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm"), color);
            _listSurface.Print(63, i, Fit(players, _listSurface.Width - 63), color);
        }
        if (_saves.Count > ShownSaves)
            _listSurface.Print(0, ShownSaves + 1, $"{_selected + 1}/{_saves.Count}  {GameTexts.Instance.Get("menu-load-keys")}", Color.Yellow);
        else
            _listSurface.Print(0, ShownSaves + 1, GameTexts.Instance.Get("menu-load-keys"), Color.Yellow);
    }

    private static string Fit(string text, int width)
    {
        return text.Length <= width ? text : text.Substring(0, Math.Max(width - 3, 0)) + "...";
    }

    private void ScrollTo(int row)
    {
        _firstVisible = row;
        Draw();
    }

    private void MoveSelection(int delta)
    {
        _selected = Math.Clamp(_selected + delta, 0, _saves.Count - 1);
        _firstVisible = ScrollViewport.KeepRowVisible(_firstVisible, _selected, ShownSaves);
    }

    private void Load()
    {
        if (SelectedSave is null)
        {
            SetStatus(GameTexts.Instance.Get("menu-load-nothing-selected"), Color.AnsiRedBright);
            return;
        }
        if (!MenuInput.TryGetPort(PortField.Text, out int port, out string error))
        {
            SetStatus(error, Color.AnsiRedBright);
            return;
        }

        OnLoadSignal?.Invoke(SelectedSave, port);
    }

    private void Back()
    {
        OnBackSignal?.Invoke();
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.Enter))
            Load();
        else if (keyboard.IsKeyPressed(Keys.Escape))
            Back();
        else if (keyboard.IsKeyPressed(Keys.Up) && _saves.Count > 0)
            MoveSelection(-1);
        else if (keyboard.IsKeyPressed(Keys.Down) && _saves.Count > 0)
            MoveSelection(1);
        else
            return ProcessTextFields(keyboard);

        Draw();
        return true;
    }
}
