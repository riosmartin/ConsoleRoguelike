using SadConsole.Input;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Banking;

/// <summary>
/// Asks over the stash for an amount of gold, which has to be above 0 and no more than there is.
/// </summary>
public class GoldAmountScreen : MarginContainer, TopLevelScreen
{
    private const int MenuWidth = 48;
    private const int MenuHeight = 11;
    private const int MaxDigits = 9;

    public delegate void OnConfirmSignalEvent(int amount);
    public delegate void OnBackSignalEvent();
    public event OnConfirmSignalEvent OnConfirmSignal;
    public event OnBackSignalEvent OnBackSignal;

    private readonly ControlHost _controls;
    private readonly Label _statusLabel;

    public TextBox AmountField { get; }
    public BaseStashScreen StashScreen { get; private set; }
    public string Status => _statusLabel.DisplayText;

    public GoldAmountScreen() : base(GameTexts.Instance.Get("ui-gold-amount"), new ScreenSurface(MenuWidth - 4, MenuHeight - 2))
    {
        Position = new Point(RootScreen.ScreenSize.X / 2 - MenuWidth / 2, RootScreen.ScreenSize.Y / 2 - MenuHeight / 2);
        UseMouse = true;
        ContainedScreen.UseMouse = true;
        _controls = new ControlHost();
        ContainedScreen.SadComponents.Add(_controls);

        AmountField = new TextBox(MaxDigits + 2);
        AmountField.MaxLength = MaxDigits;
        AmountField.Position = new Point(ContainedScreen.Width / 2 - AmountField.Width / 2, 1);
        _controls.Add(AmountField);

        _statusLabel = new Label(ContainedScreen.Width - 2);
        _statusLabel.Alignment = HorizontalAlignment.Center;
        _statusLabel.Position = new Point(1, 3);
        _statusLabel.TextColor = Color.AnsiRedBright;
        _statusLabel.DisplayText = string.Empty;
        _controls.Add(_statusLabel);

        ButtonBox confirm = new ButtonBox(20, 3) { Text = GameTexts.Instance.Get("ui-gold-confirm"), Position = (1, 5) };
        confirm.Click += (_, _) => Confirm();
        _controls.Add(confirm);

        ButtonBox back = new ButtonBox(20, 3) { Text = GameTexts.Instance.Get("menu-back"), Position = (23, 5) };
        back.Click += (_, _) => Back();
        _controls.Add(back);
        _controls.FocusedControl = AmountField;
    }

    /// <summary>
    /// An empty amount and no message, for the way of the stash it is opened from.
    /// </summary>
    public void SetStashScreen(BaseStashScreen stashScreen)
    {
        StashScreen = stashScreen;
        //The text box keeps its caret where it was: after the last amount it would be past the end of the empty text.
        AmountField.Text = string.Empty;
        AmountField.CaretPosition = 0;
        _statusLabel.DisplayText = string.Empty;
        _controls.FocusedControl = AmountField;
    }

    private void Confirm()
    {
        if (!int.TryParse(AmountField.Text, out int amount) || amount <= 0)
            return;

        //What there is can have changed while it was being written.
        if (amount > StashScreen.AvailableGold)
        {
            _statusLabel.DisplayText = GameTexts.Instance.Get("log-action-insufficient-gold");
            return;
        }

        OnConfirmSignal?.Invoke(amount);
    }

    private void Back() => OnBackSignal?.Invoke();

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.Enter))
            Confirm();
        else if (keyboard.IsKeyPressed(Keys.Escape))
            Back();
        else if (keyboard.KeysPressed.All(x => x.Character == 0 || char.IsControl(x.Character) || char.IsDigit(x.Character)))
            return AmountField.ProcessKeyboard(keyboard);

        return true;
    }
}
