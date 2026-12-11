using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Fixtures.Headless;

/// <summary>
/// Builds SadConsole <see cref="Keyboard"/> snapshots in which the given keys were just pressed.
/// </summary>
public static class KeyboardInput
{
    public static Keyboard Press(params Keys[] keys)
    {
        HeadlessGameHost host = HeadlessGameHost.Start();
        Keyboard keyboard = new Keyboard();

        host.KeyboardState.KeysDown.Clear();
        keyboard.Update(TimeSpan.FromMilliseconds(16));

        foreach (Keys key in keys)
        {
            host.KeyboardState.KeysDown.Add(key);
        }
        keyboard.Update(TimeSpan.FromMilliseconds(16));
        host.KeyboardState.KeysDown.Clear();

        return keyboard;
    }
}
