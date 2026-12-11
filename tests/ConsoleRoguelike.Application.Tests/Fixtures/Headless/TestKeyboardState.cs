using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Fixtures.Headless;

/// <summary>
/// Keyboard state controlled by the tests: the keys in <see cref="KeysDown"/> are reported as held down.
/// </summary>
public class TestKeyboardState : IKeyboardState
{
    public HashSet<Keys> KeysDown { get; } = new HashSet<Keys>();
    public bool CapsLock => false;
    public bool NumLock => false;

    public Keys[] GetPressedKeys()
    {
        return KeysDown.ToArray();
    }

    public bool IsKeyDown(Keys key)
    {
        return KeysDown.Contains(key);
    }

    public bool IsKeyUp(Keys key)
    {
        return !KeysDown.Contains(key);
    }

    public void Refresh()
    {

    }
}
