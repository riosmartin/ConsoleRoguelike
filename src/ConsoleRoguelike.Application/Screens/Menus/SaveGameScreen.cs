using ConsoleRoguelike.Multiplayer.Saves;
using SadConsole.Input;
using SadConsole.UI;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Menus;

/// <summary>
/// Naming a new save, over the map. The name is checked here; whether it is already used, when the file is written.
/// The game goes on meanwhile, and the save is of the world as it is when the server writes it.
/// </summary>
public class SaveGameScreen : MarginContainer, TopLevelScreen
{
    private const int MenuWidth = 64;
    private const int MenuHeight = 11;

    public delegate void OnSaveSignalEvent(string name);
    public delegate void OnBackSignalEvent();
    public event OnSaveSignalEvent OnSaveSignal;
    public event OnBackSignalEvent OnBackSignal;

    private readonly ControlHost _controls;
    private readonly Label _statusLabel;

    public TextBox NameField { get; }
    public string Status => _statusLabel.DisplayText;

    public SaveGameScreen() : base(GameTexts.Instance.Get("menu-save-title"), new ScreenSurface(MenuWidth - 4, MenuHeight - 2))
    {
        Position = new Point(RootScreen.ScreenSize.X / 2 - MenuWidth / 2, RootScreen.ScreenSize.Y / 2 - MenuHeight / 2);
        UseMouse = true;
        ContainedScreen.UseMouse = true;
        _controls = new ControlHost();
        ContainedScreen.SadComponents.Add(_controls);

        Label nameLabel = new Label(6);
        nameLabel.DisplayText = GameTexts.Instance.Get("menu-name");
        nameLabel.Position = new Point(2, 1);
        _controls.Add(nameLabel);

        NameField = new TextBox(ContainedScreen.Width - 12);
        NameField.MaxLength = SaveGameFolder.MaxNameLength;
        NameField.Position = new Point(9, 1);
        _controls.Add(NameField);

        _statusLabel = new Label(ContainedScreen.Width - 2);
        _statusLabel.Alignment = HorizontalAlignment.Center;
        _statusLabel.Position = new Point(1, 3);
        _statusLabel.DisplayText = string.Empty;
        _controls.Add(_statusLabel);

        ButtonBox save = new ButtonBox(24, 3) { Text = GameTexts.Instance.Get("menu-save-submit"), Position = (5, 5) };
        save.Click += (_, _) => Save();
        _controls.Add(save);

        ButtonBox back = new ButtonBox(24, 3) { Text = GameTexts.Instance.Get("menu-save-back"), Position = (31, 5) };
        back.Click += (_, _) => Back();
        _controls.Add(back);
        Reset();
    }

    /// <summary>
    /// An empty name and no message, as when the screen is opened.
    /// </summary>
    public void Reset()
    {
        //The text box keeps its caret where it was: after the last name it would be past the end of the empty text.
        NameField.Text = string.Empty;
        NameField.CaretPosition = 0;
        SetStatus(string.Empty, Color.White);
        _controls.FocusedControl = NameField;
    }

    public void SetStatus(string text, Color color)
    {
        _statusLabel.DisplayText = text;
        _statusLabel.TextColor = color;
    }

    private void Save()
    {
        if (!SaveGameFolder.IsValidName(NameField.Text, out SaveGameError? error))
        {
            SetStatus(ErrorTexts.Get(error.Value), Color.AnsiRedBright);
            return;
        }

        OnSaveSignal?.Invoke(NameField.Text.Trim());
    }

    private void Back() => OnBackSignal?.Invoke();

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (keyboard.IsKeyPressed(Keys.Enter))
            Save();
        else if (keyboard.IsKeyPressed(Keys.Escape))
            Back();
        else
            return NameField.ProcessKeyboard(keyboard);

        return true;
    }
}
