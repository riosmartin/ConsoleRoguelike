using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Banking;

/// <summary>
/// The buttons under the details: moving gold, and switching between depositing and withdrawing.
/// </summary>
public class StashModeScreen : MarginContainer
{
    public delegate void OnSignalEvent();
    public event OnSignalEvent OnGoldSignal;
    public event OnSignalEvent OnSwitchSignal;

    private const int ButtonWidth = 24;

    private readonly ControlHost _controls;

    public StashModeScreen(string goldText, string switchText) : base("", new ScreenSurface(49, 3))
    {
        _controls = new();

        ButtonBox goldButton = new ButtonBox(ButtonWidth, 3) { Text = goldText, Position = (0, 0) };
        goldButton.Click += (_, _) => OnGoldSignal?.Invoke();
        _controls.Add(goldButton);

        ButtonBox switchButton = new ButtonBox(ButtonWidth, 3) { Text = switchText, Position = (ButtonWidth + 1, 0) };
        switchButton.Click += (_, _) => OnSwitchSignal?.Invoke();
        _controls.Add(switchButton);

        ContainedScreen.SadComponents.Add(_controls);
    }
}
