using SadConsole.UI;
using SadConsole.UI.Controls;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;

namespace ConsoleRoguelike.Application.Screens.Main;

public class CharacterInfoScreen : MarginContainer
{
    private readonly Dictionary<CharacterResource, ProgressBar> _resourceBars;
    private readonly Dictionary<CharacterResource, Label> _resourceLabels;
    private readonly Label _nameLabel;
    private Character _currentCharacter;
    
    public CharacterInfoScreen(int width, int height, Character currentCharacter) : base("CHARACTER", new ScreenSurface(width - 2, height - 2))
    {
        _currentCharacter = currentCharacter ?? throw new ArgumentException("currentCharacter cannot be null");
        
        _resourceBars = new Dictionary<CharacterResource, ProgressBar>();
        _resourceLabels = new Dictionary<CharacterResource, Label>();
        _nameLabel = new Label(22);
        _nameLabel.Alignment = HorizontalAlignment.Center;

        ControlHost controls = new();
        ContainedScreen.SadComponents.Add(controls);
        controls.Add(_nameLabel);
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
        UpdateView();
    }

    public void ClearControls()
    {
        foreach (ControlBase resourceBar in _resourceBars.Values)
        {
            resourceBar.IsVisible = false;
        }

        foreach (ControlBase resourceLabel in _resourceLabels.Values)
        {
            resourceLabel.IsVisible = false;
        }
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
        if (_currentCharacter is null)
        {
            ClearControls();
            return;
        }

        int y = 1;

        _nameLabel.Position = new Point(1, y);
        _nameLabel.DisplayText = _currentCharacter.GetType().Name;
        y += 2;

        foreach (CharacterResource resource in Enum.GetValues(typeof(CharacterResource)))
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