using SadConsole.UI;
using SadConsole.UI.Controls;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Screens.Main;

public class PlayerInfoScreen : ScreenSurface
{
    private readonly Dictionary<CharacterResource, ProgressBar> _resourceBars;
    private readonly Dictionary<CharacterResource, Label> _resourceLabels;
    private Character _currentCharacter;
    
    public PlayerInfoScreen(int width, int height, Character currentCharacter) : base(width, height)
    {
        _resourceBars = new Dictionary<CharacterResource, ProgressBar>();
        _resourceLabels = new Dictionary<CharacterResource, Label>();

        _currentCharacter = currentCharacter ?? throw new ArgumentException("currentCharacter cannot be null");
        ControlHost controls = new();
        SadComponents.Add(controls);
        FocusedMode = FocusBehavior.None;

        (_resourceLabels[CharacterResource.Hp], _resourceBars[CharacterResource.Hp]) = CreateResourceBar(controls, Color.AnsiRed, "   HP", 1, 1);
        (_resourceLabels[CharacterResource.Sp], _resourceBars[CharacterResource.Sp]) = CreateResourceBar(controls, Color.AnsiGreen, "   SP", 1, 1);
        (_resourceLabels[CharacterResource.Food], _resourceBars[CharacterResource.Food]) = CreateResourceBar(controls, Color.AnsiYellow, " FOOD", 1, 1);
        (_resourceLabels[CharacterResource.RedMana], _resourceBars[CharacterResource.RedMana]) = CreateResourceBar(controls, Color.AnsiRedBright, "  RED", 1, 1);
        (_resourceLabels[CharacterResource.BlueMana], _resourceBars[CharacterResource.BlueMana]) = CreateResourceBar(controls, Color.AnsiBlueBright, " BLUE", 1, 1);
        (_resourceLabels[CharacterResource.GreenMana], _resourceBars[CharacterResource.GreenMana]) = CreateResourceBar(controls, Color.AnsiGreenBright, "GREEN", 1, 1);
        (_resourceLabels[CharacterResource.BlackMana], _resourceBars[CharacterResource.BlackMana]) = CreateResourceBar(controls, Color.AnsiMagenta, "BLACK", 1, 1);
    }

    public static (Label, ProgressBar) CreateResourceBar(ControlHost controls, Color color, string title, int x, int y)
    {
        Point barPosition = new Point(x + 6, y);
        ProgressBar bar = new ProgressBar(16, 1, HorizontalAlignment.Left);

        Label barTitle = new Label(5);
        barTitle.DisplayText = title;
        barTitle.TextColor = color;
        barTitle.Position = new Point(x, y);

        bar.BackgroundGlyph = 177;
        bar.BarGlyph = 219;
        bar.BarColor = color;
        bar.Position = barPosition;
        bar.CanFocus = false;
        bar.FocusOnMouseClick = false;

        controls.Add(barTitle);
        controls.Add(bar);

        return (barTitle, bar);
    }

    public void SetCharacter(Character character)
    {
        _currentCharacter = character;
    }

    private void UpdateResourceBar(CharacterResource resource, int currentValue, int maxValue, int y)
    {
        _resourceBars[resource].IsVisible = true;
        _resourceBars[resource].DisplayText = $"{currentValue}/{maxValue}";
        _resourceBars[resource].Progress = currentValue / (float)maxValue;
        _resourceBars[resource].Position = new Point(_resourceBars[resource].Position.X, y);
        _resourceLabels[resource].IsVisible = true;
        _resourceLabels[resource].Position = new Point(_resourceLabels[resource].Position.X, y);
    }

    public override void Update(TimeSpan delta)
    {
        base.Update(delta);
    }

    public void UpdateView()
    {
        int y = 1;
        foreach(CharacterResource resource in Enum.GetValues(typeof(CharacterResource)))
        {
            if (_currentCharacter.GetResourceMaxValue(resource) == 0)
            {
                _resourceBars[resource].IsVisible = false;
                _resourceLabels[resource].IsVisible = false;
                continue;
            }
            UpdateResourceBar(resource, _currentCharacter.GetResourceCurrentValue(resource), _currentCharacter.GetResourceMaxValue(resource), y);
            y += 2;
        }
    }
}