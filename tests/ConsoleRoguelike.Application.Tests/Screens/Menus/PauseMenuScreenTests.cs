using ConsoleRoguelike.Application.Screens.Menus;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using SadConsole.Input;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Tests.Screens.Menus;

[Collection(SadConsoleCollection.Name)]
public class PauseMenuScreenTests
{
    private int _resumes;
    private int _leaves;

    private PauseMenuScreen Create(PlayerRole role)
    {
        HeadlessGameHost.Start();
        PauseMenuScreen screen = new PauseMenuScreen(role);
        screen.OnResumeSignal += () => _resumes++;
        screen.OnLeaveSignal += () => _leaves++;
        return screen;
    }

    [Theory]
    [InlineData(PlayerRole.SinglePlayer, "[L] Back to the main menu")]
    [InlineData(PlayerRole.Host, "[L] End the game for everyone")]
    [InlineData(PlayerRole.Guest, "[L] Leave the game")]
    public void Options_DependOnTheRole(PlayerRole role, string leaveText)
    {
        PauseMenuScreen screen = Create(role);

        Assert.Contains("[Esc] Resume", ScreenText.All(screen));
        Assert.Contains(leaveText, ScreenText.All(screen));
    }

    [Fact]
    public void Mouse_ResumesSavesAndConfirmsOrCancelsLeaving()
    {
        PauseMenuScreen screen = Create(PlayerRole.SinglePlayer);
        int saves = 0;
        screen.OnSaveSignal += () => saves++;
        ControlHost controls = screen.ContainedScreen.SadComponents.OfType<ControlHost>().Single();

        void Click(string prefix)
        {
            ButtonBox button = controls.OfType<ButtonBox>().Single(x => x.IsVisible && x.Text.StartsWith(prefix));
            MouseInput.Click(screen.ContainedScreen, button.Position + new Point(button.Width / 2, 1));
        }

        Click("[Esc]");
        Click("[S]");
        Click("[L]");
        Assert.True(screen.IsConfirming);

        Click("[N]");
        Assert.False(screen.IsConfirming);
        Assert.Equal(0, _leaves);
        Click("[L]");
        Click("[Y]");

        Assert.Equal(1, _resumes);
        Assert.Equal(1, saves);
        Assert.Equal(1, _leaves);
    }

    [Fact]
    public void Escape_Resumes()
    {
        PauseMenuScreen screen = Create(PlayerRole.SinglePlayer);

        Assert.True(screen.ProcessKeyboard(KeyboardInput.Press(Keys.Escape)));

        Assert.Equal(1, _resumes);
        Assert.Equal(0, _leaves);
    }

    [Fact]
    public void Guest_LeavesWithoutBeingAsked()
    {
        PauseMenuScreen screen = Create(PlayerRole.Guest);

        screen.ProcessKeyboard(KeyboardInput.Press(Keys.L));

        Assert.Equal(1, _leaves);
    }

    [Theory]
    [InlineData(PlayerRole.Host, "Everyone will be sent back to the main menu.")]
    [InlineData(PlayerRole.SinglePlayer, "This game will be lost.")]
    public void HostAndSinglePlayer_AreAskedBeforeLeaving(PlayerRole role, string warning)
    {
        PauseMenuScreen screen = Create(role);

        screen.ProcessKeyboard(KeyboardInput.Press(Keys.L));
        Assert.True(screen.IsConfirming);
        Assert.Contains(warning, ScreenText.All(screen));
        Assert.Equal(0, _leaves);

        screen.ProcessKeyboard(KeyboardInput.Press(Keys.Y));
        Assert.Equal(1, _leaves);
    }

    [Theory]
    [InlineData(Keys.N)]
    [InlineData(Keys.Escape)]
    public void Confirmation_Refused_GoesBackToTheOptions(Keys key)
    {
        PauseMenuScreen screen = Create(PlayerRole.Host);
        screen.ProcessKeyboard(KeyboardInput.Press(Keys.L));

        screen.ProcessKeyboard(KeyboardInput.Press(key));

        Assert.False(screen.IsConfirming);
        Assert.Contains("[Esc] Resume", ScreenText.All(screen));
        Assert.Equal(0, _leaves);
        Assert.Equal(0, _resumes);
    }

    [Fact]
    public void Reset_ForgetsTheConfirmation()
    {
        PauseMenuScreen screen = Create(PlayerRole.Host);
        screen.ProcessKeyboard(KeyboardInput.Press(Keys.L));

        screen.Reset();

        Assert.False(screen.IsConfirming);
    }

    [Theory]
    [InlineData(PlayerRole.SinglePlayer, true)]
    [InlineData(PlayerRole.Host, true)]
    [InlineData(PlayerRole.Guest, false)]
    public void Save_IsOnlyForWhoeverRunsTheServer(PlayerRole role, bool canSave)
    {
        PauseMenuScreen screen = Create(role);
        int saves = 0;
        screen.OnSaveSignal += () => saves++;

        Assert.Equal(canSave, screen.CanSave);
        Assert.Equal(canSave, ScreenText.All(screen).Contains("[S] Save the game"));
        Assert.Equal(canSave, screen.ProcessKeyboard(KeyboardInput.Press(Keys.S)));
        Assert.Equal(canSave ? 1 : 0, saves);
    }
}
