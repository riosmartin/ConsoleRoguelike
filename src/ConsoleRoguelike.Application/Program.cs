using ConsoleRoguelike.Application.Presentation.Identities.Abilities;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Attributes;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Conversations;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Skills;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Stats;
using ConsoleRoguelike.Application.Presentation.Identities.Combat;
using ConsoleRoguelike.Application.Presentation.Identities.Items;
using ConsoleRoguelike.Application.Presentation.Identities.Maps;
using ConsoleRoguelike.Application.Presentation.Identities.Signposts;
using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.Demo.Inhabitants.Signposts;
using ConsoleRoguelike.Demo.Items.Materials;
using ConsoleRoguelike.Demo.Worlds;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Attributes;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.GameRules.Items;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.Shared.Logging;
using Newtonsoft.Json;
using SadConsole.Configuration;
using System.Reflection;

// Start the logging session: every log of this run goes to <project>/logs/<session ID>.log
string logsDirectory = LogSystem.FindLogsDirectory(AppContext.BaseDirectory);
LogSystem logSystem = LogSystem.StartSession(logsDirectory);

// The saves folder sits next to the logs one, as the settings. The addresses banned when hosting are kept with the saves.
string savesDirectory = Path.Combine(Path.GetDirectoryName(logsDirectory), "saves");
string settingsPath = Path.Combine(Path.GetDirectoryName(logsDirectory), "settings.json");
ApplicationScreen applicationScreen = null;

Settings.WindowTitle = "ConsoleRoguelike";
Settings.ResizeMode = Settings.WindowResizeOptions.Stretch;

// Configure how SadConsole starts up
Builder configuration = new Builder()
    .SetScreenSize(RootScreen.ScreenSize.X, RootScreen.ScreenSize.Y)
    .SetStartingScreen(CreateStartingScreen)
    .IsStartingScreenFocused(true)
    .ConfigureFonts("Fonts\\DefaultFont.font")
    ;

// Setup the engine and start the game
Game.Create(configuration);
Game.Instance.Run();

// Leave the game being played, so the others are told (and, when hosting, the game ends for them)
if (applicationScreen is not null && !applicationScreen.DisposeAsync().AsTask().Wait(TimeSpan.FromSeconds(5)))
    logSystem.Logger.Warning("The game took too long to close its connections");
Game.Instance.Dispose();

IScreenObject CreateStartingScreen(GameHost host)
{
    //Game.Instance.ToggleFullScreen();
    //A held key repeats almost at once, instead of after 0.8 s, and a tap is still one press.
    host.Keyboard.InitialRepeatDelay = 0.12f;
    //The identities look for the Demo's types among the assemblies already loaded, so the Demo is loaded first.
    _ = typeof(WorldGenerator).Assembly;
    GameIdentities gameIdentities = GameIdentities.Instance;
    GameTexts.Instance.Logger = logSystem.Logger;
    GameSettings settings = new GameSettings(settingsPath, logSystem.Logger);
    GameTexts.Instance.SetLanguage(settings.Language);

    applicationScreen = new ApplicationScreen(logSystem.Logger, savesDirectory, settings: settings);
    applicationScreen.OnExitSignal += () => Game.Instance.MonoGameInstance.Exit();
    return applicationScreen;
}
