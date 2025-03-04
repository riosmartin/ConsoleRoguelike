using SadConsole.UI;
using SadConsole.UI.Controls;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Screens;

public class PlayerInfoScreen : ScreenSurface
{
    private Character _currentCharacter;

    private readonly ProgressBar _hpBar;
    private readonly ProgressBar _mpBar;
    private readonly ProgressBar _spBar;
    private readonly ProgressBar _foodBar;
    

    public PlayerInfoScreen(int width, int height, Character currentCharacter) : base(width, height)
    {
        _currentCharacter = currentCharacter ?? throw new ArgumentException("currentCharacter cannot be null");
        ControlHost controls = new();
        SadComponents.Add(controls);
        FocusedMode = FocusBehavior.None;
        _hpBar = CreateResourceBar(controls, Color.AnsiRed, " HP ", 1, 1);
        _mpBar = CreateResourceBar(controls, Color.AnsiBlue, " MP ", 1, 3);
        _spBar = CreateResourceBar(controls, Color.AnsiGreen, " SP ", 1, 5);
        _foodBar = CreateResourceBar(controls, Color.AnsiYellow, "FOOD", 1, 7);
    }

    public ProgressBar CreateResourceBar(ControlHost controls, Color color, string title, int x, int y)
    {
        Point barPosition = new Point(x + 5, y);
        ProgressBar bar = new ProgressBar(16, 1, HorizontalAlignment.Left);
        
        Label barTitle = new Label(5);
        barTitle.DisplayText = title;
        barTitle.TextColor = color;
        barTitle.Position = new Point(x, y);

        Label barBackground = new Label(16);
        barBackground.Position = barPosition;
        barBackground.TextColor = color;
        barBackground.DisplayText = "±±±±±±±±±±±±±±±±";

        bar.BackgroundGlyph = 177;
        bar.BarGlyph = 219;
        bar.BarColor = color;
        bar.Progress = 0.75f;
        bar.Position = barPosition;
        bar.CanFocus = false;
        bar.FocusOnMouseClick = false;
        bar.DisplayText = "123/258";

        controls.Add(barTitle);
        controls.Add(barBackground);
        controls.Add(bar);

        return bar;
    }

    public void SetCharacter(Character character)
    {
        _currentCharacter = character;
    }

    private void UpdateResourceBar(ProgressBar resourceBar, int currentValue, int maxValue)
    {
        resourceBar.DisplayText = $"{currentValue}/{maxValue}";
        resourceBar.Progress = (float)currentValue / (float)maxValue;
    }

    public override void Update(TimeSpan delta)
    {
        base.Update(delta);

        UpdateResourceBar(_hpBar, _currentCharacter.Hp.CurrentValue, _currentCharacter.Hp.MaxValue);
        UpdateResourceBar(_mpBar, _currentCharacter.Mp.CurrentValue, _currentCharacter.Mp.MaxValue);
        UpdateResourceBar(_spBar, _currentCharacter.Sp.CurrentValue, _currentCharacter.Sp.MaxValue);
        UpdateResourceBar(_foodBar, _currentCharacter.Food.CurrentValue, _currentCharacter.Food.MaxValue);
    }
}