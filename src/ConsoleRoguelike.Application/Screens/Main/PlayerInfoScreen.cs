using SadConsole.UI;
using SadConsole.UI.Controls;
using ConsoleRoguelike.GameRules.Characters;

namespace ConsoleRoguelike.Application.Screens.Main;

public class PlayerInfoScreen : ScreenSurface
{
    private readonly Dictionary<CharacterResource, ProgressBar> _resourceBars;
    private Character _currentCharacter;
    
    public PlayerInfoScreen(int width, int height, Character currentCharacter) : base(width, height)
    {
        _resourceBars = new Dictionary<CharacterResource, ProgressBar>();
        

        _currentCharacter = currentCharacter ?? throw new ArgumentException("currentCharacter cannot be null");
        ControlHost controls = new();
        SadComponents.Add(controls);
        FocusedMode = FocusBehavior.None;

        _resourceBars[CharacterResource.Hp] = CreateResourceBar(controls, Color.AnsiRed, " HP ", 1, 1);
        _resourceBars[CharacterResource.Sp] = CreateResourceBar(controls, Color.AnsiGreen, " SP ", 1, 3);
        _resourceBars[CharacterResource.Food] = CreateResourceBar(controls, Color.AnsiRed, "FOOD", 1, 5);
        _resourceBars[CharacterResource.RedMana] = CreateResourceBar(controls, Color.AnsiRedBright, " RED", 1, 7);
        _resourceBars[CharacterResource.BlueMana] = CreateResourceBar(controls, Color.AnsiBlueBright, "BLUE", 1, 9);
        _resourceBars[CharacterResource.GreenMana] = CreateResourceBar(controls, Color.AnsiGreenBright, "GREN", 1, 11);
        _resourceBars[CharacterResource.BlackMana] = CreateResourceBar(controls, Color.AnsiMagenta, "BLAK", 1, 13);

    }

    public static ProgressBar CreateResourceBar(ControlHost controls, Color color, string title, int x, int y)
    {
        Point barPosition = new Point(x + 5, y);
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

        return bar;
    }

    public void SetCharacter(Character character)
    {
        _currentCharacter = character;
    }

    private static void UpdateResourceBar(ProgressBar resourceBar, int currentValue, int maxValue)
    {
        resourceBar.DisplayText = $"{currentValue}/{maxValue}";
        resourceBar.Progress = currentValue / (float)maxValue;
    }

    public override void Update(TimeSpan delta)
    {
        base.Update(delta);
    }

    public void UpdateView()
    {
        foreach(CharacterResource resource in Enum.GetValues(typeof(CharacterResource)))
        {
            UpdateResourceBar(_resourceBars[resource], _currentCharacter.GetResourceCurrentValue(resource), _currentCharacter.GetResourceMaxValue(resource));
        }
    }
}