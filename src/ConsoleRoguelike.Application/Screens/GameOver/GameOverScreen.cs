using SadConsole.Input;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.GameOver;

public class GameOverScreen : MarginContainer, TopLevelScreen
{
    public delegate void OnRestartSignalEvent();
    public event OnRestartSignalEvent OnRestartSignal;

    private readonly ControlHost _controls;
    private readonly Label _messageLabel;
    private readonly ButtonBox _restartButton;

    /// <param name="multiplayer">Whether others play too: then the whole party died, and the players go back to the lobby.</param>
    public GameOverScreen(bool multiplayer = false) : base(GameTexts.Instance.Get("ui-game-over-title"), new ScreenSurface(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2))
    {
        int centerY = ContainedScreen.Height / 2;

        _controls = new();
        _messageLabel = new Label(GameTexts.Instance.Get(multiplayer ? "ui-game-over-party" : "ui-game-over-hero"));
        _messageLabel.TextColor = Color.AnsiRedBright;
        _messageLabel.Position = (ContainedScreen.Width / 2 - _messageLabel.Width / 2, centerY - 3);
        _controls.Add(_messageLabel);

        _restartButton = new ButtonBox(40, 3);
        _restartButton.Text = GameTexts.Instance.Get(multiplayer ? "ui-game-over-lobby" : "ui-game-over-main-menu");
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
            Restart();
            return true;
        }

        return false;
    }
}
