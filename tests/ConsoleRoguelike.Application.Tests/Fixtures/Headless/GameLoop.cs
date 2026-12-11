using ConsoleRoguelike.Application.Screens;

namespace ConsoleRoguelike.Application.Tests.Fixtures.Headless;

/// <summary>
/// Drives the real game loop (<see cref="Screens.Main.MainScreen.Update"/>) the way SadConsole does every frame.
/// </summary>
public static class GameLoop
{
    private static readonly TimeSpan Frame = TimeSpan.FromMilliseconds(16);

    /// <summary>
    /// Runs frames until the engine has processed the pending turns and every event has been presented,
    /// which is when the game accepts keyboard input again.
    /// </summary>
    public static void Settle(RootScreen rootScreen, int maxFrames = 200)
    {
        rootScreen.MainScreen.Update(Frame);
        for (int i = 0; i < maxFrames && rootScreen.EventPresentationEngine.IsPresenting; i++)
        {
            rootScreen.MainScreen.Update(Frame);
        }

        Assert.False(rootScreen.EventPresentationEngine.IsPresenting, $"Events were still being presented after {maxFrames} frames");
    }
}
