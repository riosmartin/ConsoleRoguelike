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
LogSystem logSystem = LogSystem.StartSession(LogSystem.FindLogsDirectory(AppContext.BaseDirectory));

Settings.WindowTitle = "SadConsole Game";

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
Game.Instance.Dispose();

IScreenObject CreateStartingScreen(GameHost host)
{
    //Game.Instance.ToggleFullScreen();
    return CreateRootScreen();
}

RootScreen CreateRootScreen()
{
    WorldGenerator worldGenerator = new WorldGenerator();
    GameIdentities gameIdentities = GameIdentities.Instance;

    RootScreen rootScreen = new RootScreen(worldGenerator.Generate(), logSystem.Logger);
    rootScreen.OnRestartSignal += RestartGame;
    return rootScreen;
}

//A new world and new screens replace the current ones, so nothing from the previous game is kept.
void RestartGame()
{
    Game.Instance.Screen = CreateRootScreen();
    Game.Instance.Screen.IsFocused = true;
}


