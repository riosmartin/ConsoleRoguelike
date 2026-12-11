using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Shared.Logging;

namespace ConsoleRoguelike.Application.Tests.Fixtures.Headless;

/// <summary>
/// Creates the real <see cref="RootScreen"/> for a test world and lets the game loop settle,
/// so it is the hero's turn and the game accepts input.
/// </summary>
public static class GameScreens
{
    public static RootScreen Create(World world)
    {
        HeadlessGameHost.Start();
        RootScreen rootScreen = new RootScreen(world, new NullLogger());
        GameLoop.Settle(rootScreen);
        return rootScreen;
    }

    /// <summary>
    /// Presses the keys on the root screen and runs the game loop until it settles again.
    /// </summary>
    public static void Press(RootScreen rootScreen, params SadConsole.Input.Keys[] keys)
    {
        rootScreen.ProcessKeyboard(KeyboardInput.Press(keys));
        GameLoop.Settle(rootScreen);
    }

    public static string LogText(RootScreen rootScreen)
    {
        return ScreenText.All(rootScreen.MainScreen.LogScreen);
    }
}
