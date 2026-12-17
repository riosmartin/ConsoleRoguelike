using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.Multiplayer.Server;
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
        return Create(new LocalGameSession(world, new NullLogger()));
    }

    public static RootScreen Create(GameSession session, PlayerRole role = PlayerRole.SinglePlayer, HostJoinRequests joinRequests = null)
    {
        HeadlessGameHost.Start();
        RootScreen rootScreen = new RootScreen(session, role, joinRequests);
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

    /// <summary>
    /// Presents what already happened in the world as the game loop does: the screens follow the world at once, then the events are shown.
    /// </summary>
    public static void Present(RootScreen rootScreen, EventBag eventBag)
    {
        rootScreen.EventPresentationEngine.AddEvents(eventBag);
        rootScreen.OnWorldUpdated();
        GameLoop.Settle(rootScreen);
    }

    public static string LogText(RootScreen rootScreen)
    {
        return ScreenText.All(rootScreen.MainScreen.LogScreen);
    }
}
