using SadConsole.Input;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.GameOver;

public class GameOverScreen : MarginContainer, TopLevelScreen
{
    private const string Message = "You have died";

    public delegate void OnRestartSignalEvent();
    public event OnRestartSignalEvent OnRestartSignal;

    private readonly ControlHost _controls;
    private readonly Label _messageLabel;
    private readonly ButtonBox _restartButton;

    public GameOverScreen() : base("GAME OVER", new ScreenSurface(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2))
    {
        int centerY = ContainedScreen.Height / 2;

        _controls = new();
        _messageLabel = new Label(Message);
        _messageLabel.TextColor = Color.AnsiRedBright;
        _messageLabel.Position = (ContainedScreen.Width / 2 - _messageLabel.Width / 2, centerY - 3);
        _controls.Add(_messageLabel);

        _restartButton = new ButtonBox(40, 3);
        _restartButton.Text = "[Enter] Restart";
        _restartButton.Position = (ContainedScreen.Width / 2 - _restartButton.Width / 2, centerY);
        _restartButton.Click += OnRestartButtonPressed;
        _controls.Add(_restartButton);

        ContainedScreen.SadComponents.Add(_controls);
    }

    private void OnRestartButtonPressed(object sender, EventArgs args)
    {
        Restart();
    }

    private void Restart()
    {
        OnRestartSignal.Invoke();
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.Enter))
        {
            Restart();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.Escape))
        {
            Game.Instance.MonoGameInstance.Exit();
            return true;
        }

        return false;
    }
}
