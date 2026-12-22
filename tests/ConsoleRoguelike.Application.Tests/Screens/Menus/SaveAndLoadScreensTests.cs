using ConsoleRoguelike.Application.Screens.Menus;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Multiplayer.Saves;
using SadConsole.Input;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Tests.Screens.Menus;

/// <summary>
/// Naming a save, and choosing one to load.
/// </summary>
[Collection(SadConsoleCollection.Name)]
public class SaveAndLoadScreensTests
{
    private static readonly SaveGameInfo Alone = new SaveGameInfo("Alone", new DateTime(2026, 3, 1, 10, 0, 0, DateTimeKind.Utc), true, "Potamia", new List<string> { "Potamia" }, 1, "b");
    private static readonly SaveGameInfo Party = new SaveGameInfo("Party", new DateTime(2026, 2, 1, 10, 0, 0, DateTimeKind.Utc), false, "Ana", new List<string> { "Ana", "Bo" }, 1, "b");

    public SaveAndLoadScreensTests()
    {
        HeadlessGameHost.Start();
    }

    [Fact]
    public void SaveGameScreen_ValidName_IsSentTrimmed()
    {
        SaveGameScreen screen = new SaveGameScreen();
        List<string> saved = new List<string>();
        screen.OnSaveSignal += saved.Add;

        screen.NameField.Text = "  Camp 1 ";
        screen.ProcessKeyboard(KeyboardInput.Press(Keys.Enter));

        Assert.Equal(new[] { "Camp 1" }, saved);
    }

    [Fact]
    public void SaveGameScreen_MouseUsesTheSameSaveAndBackActions()
    {
        SaveGameScreen screen = new SaveGameScreen();
        List<string> saved = new();
        int backs = 0;
        screen.OnSaveSignal += saved.Add;
        screen.OnBackSignal += () => backs++;
        ControlHost controls = screen.ContainedScreen.SadComponents.OfType<ControlHost>().Single();

        void Click(string prefix)
        {
            ButtonBox button = controls.OfType<ButtonBox>().Single(x => x.Text.StartsWith(prefix));
            MouseInput.Click(screen.ContainedScreen, button.Position + new Point(button.Width / 2, 1));
        }

        screen.NameField.Text = "a/b";
        Click("[Enter]");
        Assert.Empty(saved);
        Assert.NotEmpty(screen.Status);

        screen.NameField.Text = "Camp";
        Click("[Enter]");
        Click("[Esc]");
        Assert.Equal("Camp", Assert.Single(saved));
        Assert.Equal(1, backs);
    }

    [Fact]
    public void SaveGameScreen_InvalidName_SaysWhy()
    {
        SaveGameScreen screen = new SaveGameScreen();
        int saves = 0;
        screen.OnSaveSignal += _ => saves++;

        screen.NameField.Text = "a/b";
        screen.ProcessKeyboard(KeyboardInput.Press(Keys.Enter));

        Assert.Equal(0, saves);
        Assert.Equal("Only letters, digits, spaces, '-' and '_' can be used", screen.Status);
    }

    [Fact]
    public void SaveGameScreen_EscapeGoesBack_AndResetClearsIt()
    {
        SaveGameScreen screen = new SaveGameScreen();
        int backs = 0;
        screen.OnBackSignal += () => backs++;
        screen.NameField.Text = "Camp";
        screen.SetStatus("Saved", Color.White);

        screen.ProcessKeyboard(KeyboardInput.Press(Keys.Escape));
        screen.Reset();

        Assert.Equal(1, backs);
        Assert.Equal(string.Empty, screen.NameField.Text);
        Assert.Equal(string.Empty, screen.Status);
        Assert.Contains("[Enter] Save", ScreenText.All(screen));
    }

    [Fact]
    public void LoadGameScreen_ListsTheSavesWithTheirPlayers()
    {
        LoadGameScreen screen = new LoadGameScreen();

        screen.SetSaves(new List<SaveGameInfo> { Alone, Party });

        string text = ScreenText.All(screen);
        Assert.Contains("Alone", text);
        Assert.Contains("Single player", text);
        Assert.Contains("Ana, Bo", text);
        Assert.Contains(Alone.SavedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm"), text);
        Assert.Same(Alone, screen.SelectedSave);
    }

    [Fact]
    public void LoadGameScreen_ArrowsSelect_AndEnterLoadsWithThePort()
    {
        LoadGameScreen screen = new LoadGameScreen();
        screen.SetSaves(new List<SaveGameInfo> { Alone, Party });
        List<(SaveGameInfo Save, int Port)> loads = new List<(SaveGameInfo, int)>();
        screen.OnLoadSignal += (save, port) => loads.Add((save, port));

        screen.ProcessKeyboard(KeyboardInput.Press(Keys.Down));
        screen.ProcessKeyboard(KeyboardInput.Press(Keys.Down));
        Assert.Same(Party, screen.SelectedSave);
        screen.ProcessKeyboard(KeyboardInput.Press(Keys.Up));
        screen.ProcessKeyboard(KeyboardInput.Press(Keys.Down));
        screen.PortField.Text = "47800";
        screen.ProcessKeyboard(KeyboardInput.Press(Keys.Enter));

        Assert.Equal(new[] { (Party, 47800) }, loads);
        Assert.Equal(OnlineGame.DefaultPort.ToString(), new LoadGameScreen().PortField.Text);
    }

    [Fact]
    public void LoadGameScreen_ScrollbarFollowsTheSelectedSave()
    {
        LoadGameScreen screen = new LoadGameScreen();
        screen.SetSaves(Enumerable.Range(0, 40).Select(i => Alone with { Name = $"Save {i}" }).ToList());
        int x = screen.Width - 2;
        Assert.Equal(219, screen.Surface[x, 2].Glyph);
        Assert.Equal(176, screen.Surface[x, 21].Glyph);

        MouseInput.Drag(screen, screen, new Point(x, 2), new Point(x, 21));
        Assert.Contains("Save 39", ScreenText.All(screen));
        Assert.Equal("Save 0", screen.SelectedSave.Name);

        for (int i = 0; i < 40; i++)
            screen.ProcessKeyboard(KeyboardInput.Press(Keys.Down));
        Assert.Equal(176, screen.Surface[x, 2].Glyph);
        Assert.Equal(219, screen.Surface[x, 21].Glyph);

        screen.SetSaves(new List<SaveGameInfo> { Alone });
        Assert.Equal(Color.Black, screen.Surface[x, 21].Foreground);
    }

    [Fact]
    public void LoadGameScreen_WithoutSavesOrAPort_SaysWhy()
    {
        LoadGameScreen screen = new LoadGameScreen();
        int loads = 0;
        screen.OnLoadSignal += (_, _) => loads++;

        screen.SetSaves(new List<SaveGameInfo>());
        Assert.Contains("There are no saved games", ScreenText.All(screen));
        screen.ProcessKeyboard(KeyboardInput.Press(Keys.Enter));
        Assert.Equal("There is no save to load", screen.Status);

        screen.SetSaves(new List<SaveGameInfo> { Party });
        screen.PortField.Text = "port";
        screen.ProcessKeyboard(KeyboardInput.Press(Keys.Enter));
        Assert.Equal("The port must be a number from 1 to 65535", screen.Status);
        Assert.Equal(0, loads);
    }

    [Fact]
    public void SaveGameScreen_TypingAfterAReset_StartsANewName()
    {
        SaveGameScreen screen = new SaveGameScreen();
        screen.NameField.Text = "first";
        screen.NameField.CaretPosition = 5;

        screen.Reset();
        screen.ProcessKeyboard(KeyboardInput.Press(Keys.A));
        screen.ProcessKeyboard(KeyboardInput.Press(Keys.B));

        Assert.Equal("ab", screen.NameField.Text);
    }

    [Fact]
    public void MenuTextField_TypingAddsAfterItsText()
    {
        JoinScreen screen = new JoinScreen();

        screen.ProcessKeyboard(KeyboardInput.Press(Keys.Tab));
        screen.ProcessKeyboard(KeyboardInput.Press(Keys.D1));

        Assert.Equal(JoinScreen.DefaultAddress + "1", screen.AddressField.Text);
    }
}
