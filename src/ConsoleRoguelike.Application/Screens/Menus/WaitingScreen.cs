using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Menus;

/// <summary>
/// Shown while something takes a moment, like starting a game: a message, and Esc to give up.
/// </summary>
public class WaitingScreen : BaseMenuScreen
{
    public delegate void OnCancelSignalEvent();
    public event OnCancelSignalEvent OnCancelSignal;

    private readonly SadConsole.UI.Controls.Label _messageLabel;

    public string Message => _messageLabel.DisplayText;

    public WaitingScreen() : base(string.Empty)
    {
        _messageLabel = new SadConsole.UI.Controls.Label(ContainedScreen.Width - 2);
        _messageLabel.Alignment = SadConsole.HorizontalAlignment.Center;
        _messageLabel.Position = new Point(1, ContainedScreen.Height / 2 - 2);
        _controls.Add(_messageLabel);
        AddButton(GameTexts.Instance.Get("menu-waiting-cancel"), ContainedScreen.Height / 2 + 1, Cancel);
    }

    public void SetMessage(string message)
    {
        _messageLabel.DisplayText = message;
    }

    private void Cancel()
    {
        OnCancelSignal?.Invoke();
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.Escape))
        {
            Cancel();
            return true;
        }
        return false;
    }
}
