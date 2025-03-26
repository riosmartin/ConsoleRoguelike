using SadConsole.UI;
using SadConsole.UI.Controls;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Presentation.Identities.Character.Resources;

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

        foreach (CharacterResource characterResource in Enum.GetValues<CharacterResource>())
        {
            CharacterResourceIdentity resourceIdentity = GameIdentities.Instance.CharacterResourceIdentityProvider.Get(characterResource);
            (_resourceLabels[characterResource], _resourceBars[characterResource]) = CreateResourceBar(controls, resourceIdentity.Color, $"{resourceIdentity.Symbol}");
        }

    }

    public static (Label, ProgressBar) CreateResourceBar(ControlHost controls, Color color, string title)
    {
        Point barPosition = new Point(1 + 2, 1);
        ProgressBar bar = new ProgressBar(20, 1, HorizontalAlignment.Left);

        Label barTitle = new Label(1);
        barTitle.DisplayText = title;
        barTitle.TextColor = color;
        barTitle.Position = new Point(1, 1);

        bar.BackgroundGlyph = 177;
        bar.BarGlyph = 219;
        bar.BarColor = color;
        bar.DisplayTextColor = Color.Black;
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