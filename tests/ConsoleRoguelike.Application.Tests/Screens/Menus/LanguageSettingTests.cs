using ConsoleRoguelike.Application.Localization;
using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Menus;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Shared.Logging;
using SadConsole.Input;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Tests.Screens.Menus;

/// <summary>
/// Choosing the language in the start menu, and keeping it in the settings.
/// </summary>
[Collection(SadConsoleCollection.Name)]
public class LanguageSettingTests : IAsyncLifetime
{
    private const string Spanish = "es";

    private readonly string _path = Path.Combine(Path.GetTempPath(), "ConsoleRoguelikeSettings-" + Guid.NewGuid().ToString("N"), "settings.json");
    private readonly TestLogger _logger = new TestLogger();
    private ApplicationScreen _application;

    public Task InitializeAsync()
    {
        HeadlessGameHost.Start();
        return Task.CompletedTask;
    }

    public async Task DisposeAsync()
    {
        GameTexts.Instance.SetLanguage("en");
        if (_application is not null)
            await _application.DisposeAsync();
        if (Directory.Exists(Path.GetDirectoryName(_path)))
            Directory.Delete(Path.GetDirectoryName(_path), true);
    }

    private void CreateApplication()
    {
        _application = new ApplicationScreen(new NullLogger(), settings: new GameSettings(_path, _logger));
    }

    private void Press(Keys key)
    {
        _application.ProcessKeyboard(KeyboardInput.Press(key));
        _application.Update(TimeSpan.FromMilliseconds(16));
    }

    private void WriteSettings(string content)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_path));
        File.WriteAllText(_path, content);
    }

    [Fact]
    public void Language_IsChangedAtOnce_KeptInTheSettings_AndChangedBack()
    {
        CreateApplication();
        Assert.Contains("[I] Language: English", ScreenText.Lines(_application.CurrentScreen));

        Press(Keys.I);

        Assert.Equal(Spanish, GameTexts.Instance.CurrentLanguage);
        Assert.Equal(Spanish, new GameSettings(_path).Language);
        Assert.Same(_application.StartMenuScreen, _application.CurrentScreen);
        Assert.Contains("[N] Nueva partida", ScreenText.Lines(_application.CurrentScreen));
        Assert.DoesNotContain("[N] New game", ScreenText.All(_application));

        Press(Keys.I);

        Assert.Equal("en", new GameSettings(_path).Language);
        Assert.Contains("[N] New game", ScreenText.Lines(_application.CurrentScreen));
    }

    [Fact]
    public void ChangingTheLanguage_ReplacesTheMenus_WhichStillWork()
    {
        CreateApplication();
        StartMenuScreen previous = _application.StartMenuScreen;
        TestRenderer previousRenderer = (TestRenderer)previous.Renderer;
        int screens = _application.Children.Count;
        int exits = 0;
        _application.OnExitSignal += () => exits++;

        Press(Keys.I);

        Assert.NotSame(previous, _application.StartMenuScreen);
        Assert.DoesNotContain(previous, _application.Children);
        Assert.True(previousRenderer.IsDisposed);
        Assert.Equal(screens, _application.Children.Count);
        Press(Keys.H);
        Assert.Same(_application.HostScreen, _application.CurrentScreen);
        Press(Keys.Escape);
        Assert.Same(_application.StartMenuScreen, _application.CurrentScreen);
        Press(Keys.Escape);
        Assert.Equal(1, exits);
    }

    [Fact]
    public void TheButton_ChangesTheLanguageToo_AndFitsOnTheScreen()
    {
        CreateApplication();
        ScreenSurface surface = _application.StartMenuScreen.ContainedScreen;
        ButtonBox button = surface.SadComponents.OfType<ControlHost>().Single().OfType<ButtonBox>().Single(x => x.Text.StartsWith("[I]"));
        Assert.InRange(button.Position.Y + button.Height, 1, surface.Height - 2);

        button.InvokeClick();
        _application.Update(TimeSpan.FromMilliseconds(16));

        Assert.Equal(Spanish, GameTexts.Instance.CurrentLanguage);
    }

    [Fact]
    public void TheKey_OutsideTheStartMenu_DoesNotChangeTheLanguage()
    {
        CreateApplication();
        Press(Keys.H);

        Press(Keys.I);

        Assert.Equal("en", GameTexts.Instance.CurrentLanguage);
        Assert.Same(_application.HostScreen, _application.CurrentScreen);
    }

    [Fact]
    public void Settings_ByDefault_AreInSpanish()
    {
        Assert.Equal(Spanish, new GameSettings().Language);
    }

    [Fact]
    public void Settings_WithoutAFile_UseTheDefaultLanguage_AndDoNotWriteOne()
    {
        Assert.Equal(GameSettings.DefaultLanguage, new GameSettings(_path, _logger).Language);
        Assert.False(File.Exists(_path));
        Assert.Empty(_logger.Messages);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("[1, 2]")]
    [InlineData("")]
    [InlineData("{}")]
    [InlineData("{ \"Language\": null }")]
    [InlineData("{ \"Language\": \"xx\" }")]
    public void Settings_WithABrokenFile_UseTheDefaultLanguage_AndLogIt(string content)
    {
        WriteSettings(content);

        Assert.Equal(GameSettings.DefaultLanguage, new GameSettings(_path, _logger).Language);
        Assert.Single(_logger.Messages);
    }

    [Fact]
    public void Settings_ThatCannotBeWritten_AreKeptInMemory_AndLogIt()
    {
        //A folder with the name of the file.
        Directory.CreateDirectory(_path);
        GameSettings settings = new GameSettings(_path, _logger);

        settings.SetLanguage("en");

        Assert.Equal("en", settings.Language);
        Assert.Single(_logger.Messages);
    }

    [Fact]
    public void AbilityBindings_AreSavedPerHeroAndKeepTheLanguage()
    {
        GameSettings settings = new GameSettings(_path, _logger);
        settings.SetLanguage("en");
        Guid hero = Guid.NewGuid();
        string[] bindings = new string[9];
        bindings[8] = "IceBoltAbility";
        settings.SetAbilityBindings(hero, bindings);
        GameSettings loaded = new GameSettings(_path, _logger);
        Assert.Equal("en", loaded.Language);
        Assert.Equal(bindings, loaded.GetAbilityBindings(hero));
        Assert.All(loaded.GetAbilityBindings(Guid.NewGuid()), Assert.Null);
    }

    [Fact]
    public void Settings_WithoutAPath_AreKeptInMemory()
    {
        GameSettings settings = new GameSettings();

        settings.SetLanguage("other");

        Assert.Equal("other", settings.Language);
    }
}
