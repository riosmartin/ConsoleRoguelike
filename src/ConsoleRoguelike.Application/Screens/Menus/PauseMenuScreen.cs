using ConsoleRoguelike.Application.Sessions;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Menus;

/// <summary>
/// The menu Esc opens during a game, over the map. The game goes on while it is open: others keep playing.
/// The host (and the single player) can save. Leaving asks first, except for a guest, who can join again: the host's leaving
/// ends the game for everyone.
/// </summary>
public class PauseMenuScreen : MarginContainer, TopLevelScreen
{
    private const int MenuWidth = 64;
    private const int MenuHeight = 9;

    public delegate void OnSignalEvent();
    public event OnSignalEvent OnResumeSignal;
    public event OnSignalEvent OnLeaveSignal;
    public event OnSignalEvent OnSaveSignal;

    private readonly PlayerRole _role;

    public bool IsConfirming { get; private set; }

    /// <summary>
    /// Only the one running the server saves.
    /// </summary>
    public bool CanSave => _role != PlayerRole.Guest;

    public PauseMenuScreen(PlayerRole role) : base("MENU", new ScreenSurface(MenuWidth - 4, MenuHeight - 2))
    {
        _role = role;
        Position = new Point(RootScreen.ScreenSize.X / 2 - MenuWidth / 2, RootScreen.ScreenSize.Y / 2 - MenuHeight / 2);
        Draw();
    }

    private string LeaveText => _role switch
    {
        PlayerRole.Host => "[L] End the game for everyone",
        PlayerRole.Guest => "[L] Leave the game",
        _ => "[L] Back to the main menu",
    };

    private string ConfirmationText => _role == PlayerRole.Host
        ? "Everyone will be sent back to the main menu."
        : "This game will be lost.";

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
        if (IsConfirming)
        {
            PrintCentered(1, ConfirmationText, Color.AnsiYellowBright);
            PrintCentered(3, "Are you sure?", Color.White);
            PrintCentered(5, "[Y] Yes    [N] No", Color.White);
        }
        else
        {
            PrintCentered(1, "[Esc] Resume", Color.White);
            if (CanSave)
                PrintCentered(3, "[S] Save the game", Color.White);
            PrintCentered(CanSave ? 5 : 3, LeaveText, Color.White);
        }
    }

    private void PrintCentered(int y, string text, Color color)
    {
        ContainedScreen.Print(ContainedScreen.Width / 2 - text.Length / 2, y, text, color);
    }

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
            OnResumeSignal?.Invoke();
        else if (keyboard.IsKeyPressed(Keys.L))
            Leave();
        else if (keyboard.IsKeyPressed(Keys.S) && CanSave)
            OnSaveSignal?.Invoke();
        else
            return false;
        return true;
    }
}
