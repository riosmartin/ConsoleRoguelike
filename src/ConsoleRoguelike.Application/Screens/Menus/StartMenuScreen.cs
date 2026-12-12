using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Menus;

/// <summary>
/// The first screen: a new single-player game, loading a saved one, hosting a game for others, joining one, or leaving.
/// </summary>
public class StartMenuScreen : BaseMenuScreen
{
    public delegate void OnSignalEvent();
    public event OnSignalEvent OnNewGameSignal;
    public event OnSignalEvent OnLoadSignal;
    public event OnSignalEvent OnHostSignal;
    public event OnSignalEvent OnJoinSignal;
    public event OnSignalEvent OnExitSignal;

    public StartMenuScreen() : base("CONSOLE ROGUELIKE")
    {
        int y = ContainedScreen.Height / 2 - 10;
        AddButton("[N] New game", y, NewGame);
        AddButton("[L] Load game", y + 4, Load);
        AddButton("[H] Host a game", y + 8, Host);
        AddButton("[J] Join a game", y + 12, Join);
        AddButton("[Esc] Exit", y + 16, Exit);
    }

    private void Load()
    {
        OnLoadSignal?.Invoke();
    }

    private void NewGame()
    {
        OnNewGameSignal?.Invoke();
    }

    private void Host()
    {
        OnHostSignal?.Invoke();
    }

    private void Join()
    {
        OnJoinSignal?.Invoke();
    }

    private void Exit()
    {
        OnExitSignal?.Invoke();
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.N))
            NewGame();
        else if (keyboard.IsKeyPressed(Keys.L))
            Load();
        else if (keyboard.IsKeyPressed(Keys.H))
            Host();
        else if (keyboard.IsKeyPressed(Keys.J))
            Join();
        else if (keyboard.IsKeyPressed(Keys.Escape))
            Exit();
        else
            return false;

        return true;
    }
}
