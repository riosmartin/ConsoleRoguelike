using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Menus;

/// <summary>
/// The first screen: a new single-player game, loading a saved one, hosting a game for others, joining one, or leaving.
/// With several languages, also the one of the game, which can only be changed here.
/// </summary>
public class StartMenuScreen : BaseMenuScreen
{
    public delegate void OnSignalEvent();
    public event OnSignalEvent OnNewGameSignal;
    public event OnSignalEvent OnLoadSignal;
    public event OnSignalEvent OnHostSignal;
    public event OnSignalEvent OnJoinSignal;
    public event OnSignalEvent OnExitSignal;

    /// <summary>
    /// Raised to change to the next language.
    /// </summary>
    public event OnSignalEvent OnLanguageSignal;

    private static bool CanChangeLanguage => GameTexts.Instance.Languages.Count() > 1;

    public StartMenuScreen() : base("CONSOLE ROGUELIKE")
    {
        int y = ContainedScreen.Height / 2 - 10;
        AddButton(GameTexts.Instance.Get("menu-start-new-game"), y, NewGame);
        AddButton(GameTexts.Instance.Get("menu-start-load"), y + 4, Load);
        AddButton(GameTexts.Instance.Get("menu-start-host"), y + 8, Host);
        AddButton(GameTexts.Instance.Get("menu-start-join"), y + 12, Join);
        AddButton(GameTexts.Instance.Get("menu-start-exit"), y + 16, Exit);
        if (CanChangeLanguage)
            AddButton(GameTexts.Instance.Get("menu-start-language", ("language", GameTexts.Instance.GetLanguageName(GameTexts.Instance.CurrentLanguage))), y + 20, ChangeLanguage);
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

    private void ChangeLanguage()
    {
        OnLanguageSignal?.Invoke();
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
        else if (keyboard.IsKeyPressed(Keys.I) && CanChangeLanguage)
            ChangeLanguage();
        else if (keyboard.IsKeyPressed(Keys.Escape))
            Exit();
        else
            return false;

        return true;
    }
}
