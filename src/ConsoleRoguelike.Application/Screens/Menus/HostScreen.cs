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

    public HostScreen() : base("HOST A GAME")
    {
        int y = ContainedScreen.Height / 2 - 8;
        NameField = AddTextField("Name", y, string.Empty, MenuInput.MaxNameLength);
        PortField = AddTextField("Port", y + 2, OnlineGame.DefaultPort.ToString(), 5);
        AddButton("[Enter] Host", y + 6, Host);
        AddButton("[Esc] Back", y + 10, Back);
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
