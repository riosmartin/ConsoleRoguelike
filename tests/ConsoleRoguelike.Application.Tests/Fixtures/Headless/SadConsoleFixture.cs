namespace ConsoleRoguelike.Application.Tests.Fixtures.Headless;

/// <summary>
/// Starts the headless SadConsole host once for the <see cref="SadConsoleCollection"/>.
/// </summary>
public class SadConsoleFixture
{
    public HeadlessGameHost Host { get; } = HeadlessGameHost.Start();
}
