using ConsoleRoguelike.Application.Sessions;
using SadConsole.Input;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Menus;

/// <summary>
/// Hosting a game: the host's name, the port others join on, and whether their versions must match.
/// </summary>
public class HostScreen : BaseMenuScreen
{
    public delegate void OnHostSignalEvent(string playerName, int port, bool allowDifferentVersions);
    public delegate void OnBackSignalEvent();
    public event OnHostSignalEvent OnHostSignal;
    public event OnBackSignalEvent OnBackSignal;

    private readonly ButtonBox _versionsButton;
    private bool _allowDifferentVersions;

    public TextBox NameField { get; }
    public TextBox PortField { get; }

    public HostScreen() : base(GameTexts.Instance.Get("menu-host-title"))
    {
        int y = ContainedScreen.Height / 2 - 8;
        NameField = AddTextField(GameTexts.Instance.Get("menu-name"), y, string.Empty, MenuInput.MaxNameLength);
        PortField = AddTextField(GameTexts.Instance.Get("menu-port"), y + 2, OnlineGame.DefaultPort.ToString(), 5);
        _versionsButton = AddButton(string.Empty, y + 4, ToggleVersionCheck);
        SetAllowDifferentVersions(false);
        AddButton(GameTexts.Instance.Get("menu-host-confirm"), y + 8, Host);
        AddButton(GameTexts.Instance.Get("menu-back"), y + 12, Back);
    }

    internal void SetAllowDifferentVersions(bool allowDifferentVersions)
    {
        _allowDifferentVersions = allowDifferentVersions;
        _versionsButton.Text = GameTexts.Instance.Get(_allowDifferentVersions ? "menu-host-different-versions-on" : "menu-host-different-versions-off");
    }

    private void ToggleVersionCheck()
    {
        SetAllowDifferentVersions(!_allowDifferentVersions);
    }

    private void Host()
    {
        if (!MenuInput.TryGetName(NameField.Text, out string name, out string nameError))
        {
            SetStatus(nameError, Color.AnsiRedBright);
            return;
        }
        if (!MenuInput.TryGetPort(PortField.Text, out int port, out string portError))
        {
            SetStatus(portError, Color.AnsiRedBright);
            return;
        }

        OnHostSignal?.Invoke(name, port, _allowDifferentVersions);
    }

    private void Back()
    {
        OnBackSignal?.Invoke();
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.Enter))
            Host();
        else if (keyboard.IsKeyPressed(Keys.Escape))
            Back();
        else if (keyboard.IsKeyPressed(Keys.F4))
            ToggleVersionCheck();
        else
            return ProcessTextFields(keyboard);

        return true;
    }
}
