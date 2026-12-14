using SadConsole.UI;
using SadConsole.UI.Controls;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Factions;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Factions;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Application.Presentation.Identities.Maps;
using ConsoleRoguelike.Application.Presentation.Identities.Players;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Application.Screens.Main;

public class InhabitantInfoScreen : MarginContainer
{
    private readonly Dictionary<CharacterResource, ProgressBar> _resourceBars;
    private readonly Dictionary<CharacterResource, Label> _resourceLabels;
    private readonly Dictionary<CharacterFaction, Label> _factionLabels;
    private readonly Label _hostileLabel;
    private readonly Label _awayLabel;
    private readonly Label _deadLabel;
    private readonly Label _turnLabel;
    private readonly Label _nameLabel;
    private readonly World _world;
    private readonly PlayerCharacter _hero;
    private readonly Func<PlayerCharacter, bool> _isAway;
    private TileInhabitant _currentInhabitant;

    /// <param name="isAway">Whether a player's connection is lost. Nobody is away when it isn't given.</param>
    public InhabitantInfoScreen(int width, int height, TileInhabitant currentInhabitant, PlayerCharacter hero, World world, Func<PlayerCharacter, bool> isAway = null) : base(GameTexts.Instance.Get("ui-character-title"), new ScreenSurface(width - 2, height - 2))
    {
        _currentInhabitant = currentInhabitant ?? throw new ArgumentException($"{nameof(currentInhabitant)} cannot be null");
        _world = world ?? throw new ArgumentNullException(nameof(world));
        _hero = hero ?? throw new ArgumentNullException(nameof(hero));
        _isAway = isAway ?? (_ => false);
        
        _resourceBars = new Dictionary<CharacterResource, ProgressBar>();
        _resourceLabels = new Dictionary<CharacterResource, Label>();
        _factionLabels = new Dictionary<CharacterFaction, Label>();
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

        foreach (CharacterFaction faction in Enum.GetValues<CharacterFaction>())
        {
            FactionIdentity factionIdentity = GameIdentities.Instance.FactionIdentityProvider.Get(faction);
            _factionLabels[faction] = CreateLabel(controls, factionIdentity.Color, factionIdentity.Name);
        }

        _hostileLabel = CreateLabel(controls, Color.Red, GameTexts.Instance.Get("ui-character-hostile"));
        _awayLabel = CreateLabel(controls, GameIdentities.Instance.PlayerIdentityProvider.GetAwayMarker().Color, GameTexts.Instance.Get("ui-character-away"));
        _deadLabel = CreateLabel(controls, Color.Gray, GameTexts.Instance.Get("ui-character-dead"));
        _turnLabel = CreateLabel(controls, Color.White, string.Empty);
        _turnLabel.Position = new Point(1, ContainedScreen.Height - 2);
    }

    private static Label CreateLabel(ControlHost controls, Color color, string text)
    {
        Label label = new Label(22);
        label.DisplayText = text;
        label.TextColor = color;
        label.IsVisible = false;
        controls.Add(label);

        return label;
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

    public void SetInhabitant(TileInhabitant inhabitant)
    {
        _currentInhabitant = inhabitant;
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

        foreach (ControlBase factionLabel in _factionLabels.Values)
        {
            factionLabel.IsVisible = false;
        }

        _hostileLabel.IsVisible = false;
        _awayLabel.IsVisible = false;
        _deadLabel.IsVisible = false;
        _turnLabel.IsVisible = false;
    }

    private static void ShowLabel(Label label, int y)
    {
        label.IsVisible = true;
        label.Position = new Point(1, y);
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
        ClearControls();

        if (_currentInhabitant is null)
            UpdateViewWithNullInhabitant();
        else if (_currentInhabitant is Character character)
            UpdateViewWithCharacter(character);
        else
            UpdateViewWithInhabitant(_currentInhabitant);

        UpdateTurn();
    }

    //With other players, the bottom line tells whose turn it is, in the colour of that player.
    private void UpdateTurn()
    {
        if (_world.Players.Count < 2 || _world.CurrentCharacter() is not PlayerCharacter player)
            return;

        _turnLabel.DisplayText = player == _hero ? GameTexts.Instance.Get("ui-turn-hero") : GameTexts.Instance.Get("ui-turn-player", ("player", player.Name));
        _turnLabel.TextColor = GameIdentities.Instance.PlayerIdentityProvider.GetColor(PlayerIdentityProvider.GetSlot(_world, player));
        _turnLabel.IsVisible = true;
    }

    private void UpdateViewWithNullInhabitant()
    {
        _nameLabel.Position = new Point(1, 1);
        _nameLabel.DisplayText = GameTexts.Instance.Get("ui-character-none");
    }

    private void UpdateViewWithInhabitant(TileInhabitant inhabitant)
    {
        int y = 1;
        _nameLabel.Position = new Point(1, y);
        TileInhabitantIdentity inhabitantIdentity = GameIdentities.Instance.TileInhabitantIdentityProvider.Get(inhabitant);
        _nameLabel.DisplayText = inhabitantIdentity.Name;
    }

    private void UpdateViewWithCharacter(Character character)
    {
        int y = 1;
        _nameLabel.Position = new Point(1, y);
        TileInhabitantIdentity characterIdentity = GameIdentities.Instance.TileInhabitantIdentityProvider.Get(character);
        _nameLabel.DisplayText = characterIdentity.GetFullName(character);
        y += 2;

        foreach (CharacterResource resource in Enum.GetValues(typeof(CharacterResource)))
        {

            //Only the player consumes food.
            if (character.GetResourceMaxValue(resource) == 0 || (resource is CharacterResource.Food && character is not PlayerCharacter))
            {
                _resourceBars[resource].IsVisible = false;
                _resourceLabels[resource].IsVisible = false;
                continue;
            }
            UpdateResourceBar(resource, character.GetResourceCurrentValue(resource), character.GetResourceMaxValue(resource), y);
            y += 2;
        }

        foreach (CharacterFaction faction in Enum.GetValues<CharacterFaction>().Where(character.HasFaction))
        {
            ShowLabel(_factionLabels[faction], y);
            y++;
        }

        if (character.IsHostileTo(_hero, _world))
        {
            ShowLabel(_hostileLabel, y);
            y++;
        }

        if (character is PlayerCharacter player)
        {
            if (player.IsDead)
            {
                ShowLabel(_deadLabel, y);
                y++;
            }

            if (_isAway(player))
                ShowLabel(_awayLabel, y);
        }
    }
}