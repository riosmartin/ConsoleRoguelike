using ConsoleRoguelike.Demo.Characters.Actions;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Conversations;

public class RestHoursScreen : MarginContainer
{
    private readonly World _world;
    private readonly int _pricePerHour;
    private readonly Label _duration;
    private readonly Label _price;
    private readonly Label _wake;
    private readonly Label _recovery;
    public int Hours { get; private set; } = RestAction.DefaultHours;
    public event Action<int> OnConfirm;
    public event Action OnBack;

    public RestHoursScreen(World world, int pricePerHour = RestAction.PricePerHour, Action onPack = null) : base(GameTexts.Instance.Get("ui-rest-title"), new ScreenSurface(54, 13))
    {
        _world = world;
        _pricePerHour = pricePerHour;
        UseMouse = true;
        ContainedScreen.UseMouse = true;
        ControlHost controls = new();
        ContainedScreen.SadComponents.Add(controls);
        _duration = AddLabel(controls, 1);
        _price = AddLabel(controls, 3);
        _wake = AddLabel(controls, 4);
        _recovery = AddLabel(controls, 5);
        AddButton(controls, "-", 5, 7, () => Change(-1));
        AddButton(controls, "+", 43, 7, () => Change(1));
        AddButton(controls, GameTexts.Instance.Get("ui-rest-confirm"), 1, 10, () => OnConfirm?.Invoke(Hours), 25);
        AddButton(controls, GameTexts.Instance.Get("menu-back"), 28, 10, () => OnBack?.Invoke(), 25);
        if (onPack is not null)
            AddButton(controls, GameTexts.Instance.Get("ui-tent-pack"), 15, 7, onPack, 24);
        Refresh();
    }

    private static Label AddLabel(ControlHost controls, int row)
    {
        Label label = new(52) { Position = (1, row), Alignment = HorizontalAlignment.Center };
        controls.Add(label);
        return label;
    }

    private static void AddButton(ControlHost controls, string text, int x, int y, Action onClick, int width = 6)
    {
        ButtonBox button = new(width, 3) { Text = text, Position = (x, y) };
        button.Click += (_, _) => onClick();
        controls.Add(button);
    }

    private void Change(int delta)
    {
        Hours = Math.Clamp(Hours + delta, RestAction.MinimumHours, RestAction.MaximumHours);
        Refresh();
    }

    public void Refresh()
    {
        int wakeRound = _world.CurrentRound + Hours * WorldClock.RoundsPerHour;
        int price = Hours * _pricePerHour;
        _duration.DisplayText = GameTexts.Instance.Get("ui-rest-duration", ("hours", Hours));
        _price.DisplayText = GameTexts.Instance.Get("ui-rest-price", ("price", price), ("total", price * _world.Players.Count));
        _wake.DisplayText = GameTexts.Instance.Get("ui-rest-wake", ("time", WorldClock.Format(wakeRound)), ("day", (int)WorldClock.Day(wakeRound)));
        _recovery.DisplayText = GameTexts.Instance.Get("ui-rest-recovery", ("percent", Math.Min(Hours * 100 / 8, 100)));
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.Left) || keyboard.IsKeyPressed(Keys.Down))
            Change(-1);
        else if (keyboard.IsKeyPressed(Keys.Right) || keyboard.IsKeyPressed(Keys.Up))
            Change(1);
        else if (keyboard.IsKeyPressed(Keys.Enter))
            OnConfirm?.Invoke(Hours);
        else if (keyboard.IsKeyPressed(Keys.Escape))
            OnBack?.Invoke();
        return true;
    }
}
