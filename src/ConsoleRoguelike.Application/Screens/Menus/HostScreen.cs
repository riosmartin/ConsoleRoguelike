using ConsoleRoguelike.Application.Sessions;
using SadConsole.Input;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Menus;

/// <summary>
/// Hosting a game: the host's name and the port others join on.
/// </summary>
public class HostScreen : BaseMenuScreen
{
    public delegate void OnHostSignalEvent(string playerName, int port);
    public delegate void OnBackSignalEvent();
    public event OnHostSignalEvent OnHostSignal;
    public event OnBackSignalEvent OnBackSignal;

    public TextBox NameField { get; }
    public TextBox PortField { get; }

    public HostScreen() : base(GameTexts.Instance.Get("menu-host-title"))
    {
        int y = ContainedScreen.Height / 2 - 8;
        NameField = AddTextField(GameTexts.Instance.Get("menu-name"), y, string.Empty, MenuInput.MaxNameLength);
        PortField = AddTextField(GameTexts.Instance.Get("menu-port"), y + 2, OnlineGame.DefaultPort.ToString(), 5);
        AddButton(GameTexts.Instance.Get("menu-host-confirm"), y + 6, Host);
        AddButton(GameTexts.Instance.Get("menu-back"), y + 10, Back);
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

        OnHostSignal?.Invoke(name, port);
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
        else
            return ProcessTextFields(keyboard);

        return true;
    }
}
