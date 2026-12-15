using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Trading;

public class TradeModeScreen : MarginContainer
{
    public delegate void OnSwitchSignalEvent();
    public event OnSwitchSignalEvent OnSwitchSignal;

    private readonly ControlHost _controls;
    private readonly ButtonBox _button;
    private readonly string _shortcut;

    public TradeModeScreen(bool buy, string shortcut = "Q") : base("", new ScreenSurface(49, 3))
    {
        _shortcut = shortcut;
        _controls = new();
        _button = new ButtonBox(40, 3);
        SetBuying(buy);
        _button.Position = (ContainedScreen.Width / 2 - _button.Width / 2, 0);
        _button.Click += ButtonPressed;
        _controls.Add(_button);

        ContainedScreen.SadComponents.Add(_controls);
    }

    public void SetBuying(bool buying)
    {
        _button.Text = GameTexts.Instance.Get(buying ? "ui-switch-to-sell" : "ui-switch-to-buy", ("shortcut", _shortcut));
    }

    private void ButtonPressed(object sender, EventArgs args)
    {
        OnSwitchSignal.Invoke();
    }
}
