using Microsoft.Xna.Framework.Input;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Inventories;

public class TradeModeScreen : MarginContainer
{
    public delegate void OnSwitchSignalEvent();
    public event OnSwitchSignalEvent OnSwitchSignal;

    private readonly ControlHost _controls;
    private readonly ButtonBox _button;

    public TradeModeScreen(bool buy) : base("", new ScreenSurface(49, 3))
    {
        _controls = new();
        _button = new ButtonBox(40, 3);
        _button.Text = buy ? "[Q] Switch to Sell menu" : "[Q] Switch to Buy menu";        
        _button.Position = (ContainedScreen.Width  / 2 - _button.Width / 2, 0);
        _button.Click += ButtonPressed;
        _controls.Add(_button);

        ContainedScreen.SadComponents.Add(_controls);
    }

    private void ButtonPressed(object sender, EventArgs args)
    {
        OnSwitchSignal.Invoke();
    }
}