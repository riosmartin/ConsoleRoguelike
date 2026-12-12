using SadConsole.Input;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Menus;

/// <summary>
/// A full-screen menu: centered labels and buttons, text fields with a title, and a status line for what is going on.
/// Every button has a key, shown in its text, so the menus work with the keyboard as the rest of the game.
/// </summary>
public abstract class BaseMenuScreen : MarginContainer
{
    protected const int ButtonWidth = 40;
    private const int FieldTitleWidth = 12;

    protected readonly ControlHost _controls;
    private readonly List<TextBox> _textFields = new List<TextBox>();
    private readonly Label _statusLabel;

    public string Status => _statusLabel.DisplayText;

    protected BaseMenuScreen(string title) : base(title, new ScreenSurface(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2))
    {
        _controls = new ControlHost();
        ContainedScreen.SadComponents.Add(_controls);
        UseKeyboard = true;

        _statusLabel = new Label(ContainedScreen.Width - 2);
        _statusLabel.Alignment = HorizontalAlignment.Center;
        _statusLabel.Position = new Point(1, ContainedScreen.Height - 2);
        _statusLabel.DisplayText = string.Empty;
        _controls.Add(_statusLabel);
    }

    protected int CenterX => ContainedScreen.Width / 2;

    public void SetStatus(string text, Color color)
    {
        _statusLabel.DisplayText = text;
        _statusLabel.TextColor = color;
    }

    protected Label AddLabel(string text, int y, Color color)
    {
        Label label = new Label(Math.Max(text.Length, 1));
        label.DisplayText = text;
        label.TextColor = color;
        label.Position = new Point(CenterX - label.Width / 2, y);
        _controls.Add(label);
        return label;
    }

    protected ButtonBox AddButton(string text, int y, Action onClick)
    {
        ButtonBox button = new ButtonBox(ButtonWidth, 3);
        button.Text = text;
        button.Position = new Point(CenterX - button.Width / 2, y);
        button.Click += (_, _) => onClick();
        _controls.Add(button);
        return button;
    }

    /// <summary>
    /// A text field with its title on its left. The first one added starts focused.
    /// </summary>
    protected TextBox AddTextField(string title, int y, string text, int maxLength)
    {
        int left = CenterX - (FieldTitleWidth + ButtonWidth) / 2;

        Label titleLabel = new Label(FieldTitleWidth);
        titleLabel.DisplayText = title;
        titleLabel.Position = new Point(left, y);
        _controls.Add(titleLabel);

        TextBox textBox = new TextBox(ButtonWidth);
        textBox.MaxLength = maxLength;
        textBox.Text = text;
        textBox.CaretPosition = text.Length;
        textBox.Position = new Point(left + FieldTitleWidth, y);
        _controls.Add(textBox);
        _textFields.Add(textBox);

        if (_textFields.Count == 1)
            _controls.FocusedControl = textBox;
        return textBox;
    }

    /// <summary>
    /// Types into the focused text field. Tab and the arrows move between the fields.
    /// </summary>
    protected bool ProcessTextFields(Keyboard keyboard)
    {
        if (_textFields.Count == 0)
            return false;

        int focused = _textFields.IndexOf(_controls.FocusedControl as TextBox);
        if (keyboard.IsKeyPressed(Keys.Tab) || keyboard.IsKeyPressed(Keys.Down))
        {
            _controls.FocusedControl = _textFields[(focused + 1) % _textFields.Count];
            return true;
        }
        if (keyboard.IsKeyPressed(Keys.Up))
        {
            _controls.FocusedControl = _textFields[(focused - 1 + _textFields.Count) % _textFields.Count];
            return true;
        }

        return focused >= 0 && _textFields[focused].ProcessKeyboard(keyboard);
    }
}
