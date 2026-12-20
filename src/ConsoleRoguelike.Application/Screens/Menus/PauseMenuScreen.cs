using ConsoleRoguelike.Application.Sessions;
using SadConsole.Input;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Menus;

/// <summary>
/// The menu Esc opens during a game, over the map. The game goes on while it is open: others keep playing.
/// The host (and the single player) can save. Leaving asks first, except for a guest, who can join again: the host's leaving
/// ends the game for everyone.
/// </summary>
public class PauseMenuScreen : MarginContainer, TopLevelScreen
{
    private const int MenuWidth = 64;
    private const int MenuHeight = 17;

    public delegate void OnSignalEvent();
    public event OnSignalEvent OnResumeSignal;
    public event OnSignalEvent OnLeaveSignal;
    public event OnSignalEvent OnSaveSignal;
    public event OnSignalEvent OnKeyboardSettingsSignal;

    private readonly PlayerRole _role;
    private readonly ControlHost _controls = new();
    private readonly ButtonBox _resume;
    private readonly ButtonBox _save;
    private readonly ButtonBox _leave;
    private readonly ButtonBox _keyboard;
    private readonly ButtonBox _yes;
    private readonly ButtonBox _no;

    public bool IsConfirming { get; private set; }

    /// <summary>
    /// Only the one running the server saves.
    /// </summary>
    public bool CanSave => _role != PlayerRole.Guest;

    public PauseMenuScreen(PlayerRole role) : base(GameTexts.Instance.Get("menu-pause-title"), new ScreenSurface(MenuWidth - 4, MenuHeight - 2))
    {
        _role = role;
        Position = new Point(RootScreen.ScreenSize.X / 2 - MenuWidth / 2, RootScreen.ScreenSize.Y / 2 - MenuHeight / 2);
        UseMouse = true;
        ContainedScreen.UseMouse = true;
        ContainedScreen.SadComponents.Add(_controls);

        _resume = AddButton(GameTexts.Instance.Get("menu-pause-resume"), 40, 10, 0, Resume);
        _save = AddButton(GameTexts.Instance.Get("menu-pause-save"), 40, 10, 4, Save);
        _keyboard = AddButton(GameTexts.Instance.Get("menu-keyboard-settings-shortcut"), 40, 10, CanSave ? 8 : 4, () => OnKeyboardSettingsSignal?.Invoke());
        _leave = AddButton(LeaveText, 40, 10, CanSave ? 12 : 8, Leave);
        _yes = AddButton(GameTexts.Instance.Get("menu-pause-yes"), 24, 5, 6, Leave);
        _no = AddButton(GameTexts.Instance.Get("menu-pause-no"), 24, 31, 6, Reset);
        Draw();
    }

    private ButtonBox AddButton(string text, int width, int x, int y, Action action)
    {
        ButtonBox button = new ButtonBox(width, 3) { Text = text, Position = (x, y) };
        button.Click += (_, _) => action();
        _controls.Add(button);
        return button;
    }

    private string LeaveText => _role switch
    {
        PlayerRole.Host => GameTexts.Instance.Get("menu-pause-end"),
        PlayerRole.Guest => GameTexts.Instance.Get("menu-pause-leave"),
        _ => GameTexts.Instance.Get("menu-pause-main-menu"),
    };

    private string ConfirmationText => GameTexts.Instance.Get(_role == PlayerRole.Host ? "menu-pause-end-warning" : "menu-pause-lost-warning");

    /// <summary>
    /// Opens the menu with its options, not the confirmation.
    /// </summary>
    public void Reset()
    {
        IsConfirming = false;
        Draw();
    }

    private void Draw()
    {
        ContainedScreen.Clear();
        _resume.IsVisible = !IsConfirming;
        _save.IsVisible = !IsConfirming && CanSave;
        _leave.IsVisible = !IsConfirming;
        _keyboard.IsVisible = !IsConfirming;
        _yes.IsVisible = IsConfirming;
        _no.IsVisible = IsConfirming;

        if (IsConfirming)
        {
            PrintCentered(1, ConfirmationText, Color.AnsiYellowBright);
            PrintCentered(3, GameTexts.Instance.Get("menu-pause-confirm"), Color.White);
        }
    }

    private void PrintCentered(int y, string text, Color color)
    {
        ContainedScreen.Print(ContainedScreen.Width / 2 - text.Length / 2, y, text, color);
    }

    private void Resume() => OnResumeSignal?.Invoke();
    private void Save() => OnSaveSignal?.Invoke();

    private void Leave()
    {
        if (_role == PlayerRole.Guest || IsConfirming)
        {
            OnLeaveSignal?.Invoke();
            return;
        }

        IsConfirming = true;
        Draw();
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (IsConfirming)
        {
            if (keyboard.IsKeyPressed(Keys.Y))
                Leave();
            else if (keyboard.IsKeyPressed(Keys.N) || keyboard.IsKeyPressed(Keys.Escape))
                Reset();
            else
                return false;
            return true;
        }

        if (keyboard.IsKeyPressed(Keys.Escape))
            Resume();
        else if (keyboard.IsKeyPressed(Keys.K))
            OnKeyboardSettingsSignal?.Invoke();
        else if (keyboard.IsKeyPressed(Keys.L))
            Leave();
        else if (keyboard.IsKeyPressed(Keys.S) && CanSave)
            Save();
        else
            return false;
        return true;
    }
}
