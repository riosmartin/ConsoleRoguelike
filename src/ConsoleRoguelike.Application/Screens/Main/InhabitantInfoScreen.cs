using SadConsole.UI;
using SadConsole.UI.Controls;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Factions;
using ConsoleRoguelike.GameRules.Combat;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Factions;
using ConsoleRoguelike.Application.Presentation.Identities.Characters.Resources;
using ConsoleRoguelike.Application.Presentation.Identities.Maps;
using ConsoleRoguelike.Application.Presentation.Identities.Players;
using ConsoleRoguelike.Application.Presentation.Identities.TimeModes;
using ConsoleRoguelike.Application.Shared;
using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Engine.Time;
using ConsoleRoguelike.GameRules.Gathering;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Application.Screens.Main;

public class InhabitantInfoScreen : MarginContainer
{
    public delegate void OnSwitchTimeSignalEvent();

    /// <summary>
    /// Raised when the button that switches how time passes is clicked.
    /// </summary>
    public event OnSwitchTimeSignalEvent OnSwitchTimeSignal;

    private readonly Dictionary<CharacterResource, ProgressBar> _resourceBars;
    private readonly Dictionary<CharacterResource, Label> _resourceLabels;
    private readonly Dictionary<CharacterFaction, Label> _factionLabels;
    private readonly Label _hostileLabel;
    private readonly Label _awayLabel;
    private readonly Label _deadLabel;
    private readonly Label _turnLabel;
    private readonly Label _timeModeLabel;
    private readonly Label _speedLabel;
    private readonly Label _nameLabel;
    private readonly List<ColoredLabel> _tileNameLabels = new List<ColoredLabel>();
    private readonly List<ColoredLabel> _inhabitantNameLabels = new List<ColoredLabel>();
    private readonly List<Label> _buffLabels = new();
    private readonly List<Label> _attackLabels = new List<Label>();
    private IReadOnlyList<AttackPrediction> _attackPredictions;
    private string _attackError;
    private IReadOnlyList<string> _gatheringPreview;
    private readonly Label _itemCountLabel;
    private readonly World _world;
    private readonly PlayerCharacter _hero;
    private readonly Func<PlayerCharacter, bool> _isAway;
    private readonly Func<bool> _isWaiting;
    private readonly Func<bool> _isActionQueued;
    private TileInhabitant _currentInhabitant;
    private Tile? _currentTile;
    private int? _currentItemCount;
    //The controls the last update showed, which may hide. A control is only changed when what it shows changes, as any change
    //makes the whole panel be drawn again, and it is updated with every update of the world.
    private readonly HashSet<ControlBase> _shown = new HashSet<ControlBase>();

    /// <param name="isAway">Whether a player's connection is lost. Nobody is away when it isn't given.</param>
    /// <param name="isWaiting">Whether the game waits for a living player to come back. It doesn't when it isn't given.</param>
    /// <param name="isActionQueued">Whether the hero's action waits for the tick. None does when it isn't given.</param>
    public InhabitantInfoScreen(int width, int height, TileInhabitant currentInhabitant, PlayerCharacter hero, World world, Func<PlayerCharacter, bool> isAway = null, Func<bool> isWaiting = null, Func<bool> isActionQueued = null) : base(GameTexts.Instance.Get("ui-character-title"), new ScreenSurface(width - 2, height - 2))
    {
        _currentInhabitant = currentInhabitant ?? throw new ArgumentException($"{nameof(currentInhabitant)} cannot be null");
        _world = world ?? throw new ArgumentNullException(nameof(world));
        _hero = hero ?? throw new ArgumentNullException(nameof(hero));
        _isAway = isAway ?? (_ => false);
        _isWaiting = isWaiting ?? (() => false);
        _isActionQueued = isActionQueued ?? (() => false);
        
        _resourceBars = new Dictionary<CharacterResource, ProgressBar>();
        _resourceLabels = new Dictionary<CharacterResource, Label>();
        _factionLabels = new Dictionary<CharacterFaction, Label>();
        _nameLabel = new Label(22);
        _nameLabel.Alignment = HorizontalAlignment.Center;
        ControlHost controls = new();
        ContainedScreen.SadComponents.Add(controls);
        controls.Add(_nameLabel);
        _itemCountLabel = CreateLabel(controls, Color.Yellow, string.Empty);
        _itemCountLabel.Alignment = HorizontalAlignment.Center;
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
        _turnLabel.Position = new Point(1, ContainedScreen.Height - 6);
        _timeModeLabel = CreateLabel(controls, Color.White, string.Empty);
        _timeModeLabel.Position = new Point(1, ContainedScreen.Height - 5);
        _speedLabel = CreateLabel(controls, Color.White, string.Empty);
        _speedLabel.Position = new Point(1, ContainedScreen.Height - 7);

        ContainedScreen.UseMouse = true;
        ButtonBox switchButton = new ButtonBox(22, 3)
        {
            Text = GameTexts.Instance.Get("ui-time-switch"),
            Position = new Point(1, ContainedScreen.Height - 4),
            //The keys are for the map.
            CanFocus = false,
            FocusOnMouseClick = false,
        };
        switchButton.Click += (_, _) => OnSwitchTimeSignal?.Invoke();
        controls.Add(switchButton);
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

    public void SetInhabitant(TileInhabitant inhabitant, Tile? tile = null, int? itemCount = null, IReadOnlyList<AttackPrediction> attackPredictions = null, string attackError = null, IReadOnlyList<string> gatheringPreview = null)
    {
        _currentInhabitant = inhabitant;
        _currentTile = tile;
        _currentItemCount = itemCount;
        _attackPredictions = attackPredictions;
        _attackError = attackError;
        _gatheringPreview = gatheringPreview;
        UpdateView();
    }

    public void ClearAttackPreview()
    {
        _attackPredictions = null;
        _attackError = null;
        UpdateView();
    }

    //The ones that come and go: the others are always shown.
    private void HideTheOnesNotShown()
    {
        IEnumerable<ControlBase> controls = _resourceBars.Values.Cast<ControlBase>()
                                                                .Concat(_resourceLabels.Values)
                                                                .Concat(_factionLabels.Values)
                                                                .Append(_hostileLabel)
                                                                .Append(_awayLabel)
                                                                .Append(_deadLabel)
                                                                .Concat(_tileNameLabels)
                                                                .Concat(_inhabitantNameLabels)
                                                                .Concat(_attackLabels)
                                                                .Append(_nameLabel)
                                                                .Append(_itemCountLabel)
                                                                .Append(_turnLabel);
        List<ControlBase> hidden = controls.Where(x => x.IsVisible && !_shown.Contains(x)).ToList();
        if (hidden.Count == 0)
            return;

        foreach (ControlBase control in hidden)
        {
            SetVisible(control, false);
        }

        //Clear the previous controls from the rendered panel, including the decorated inhabitant name.
        ContainedScreen.GetSadComponent<ControlHost>().ForceRedrawAllControls();
    }

    private void Show(ControlBase control)
    {
        _shown.Add(control);
        SetVisible(control, true);
    }

    private static void SetVisible(ControlBase control, bool visible)
    {
        if (control.IsVisible != visible)
            control.IsVisible = visible;
    }

    private static void SetPosition(ControlBase control, Point position)
    {
        if (control.Position != position)
            control.Position = position;
    }

    private static void SetText(Label label, string text)
    {
        if (label.DisplayText != text)
            label.DisplayText = text;
    }

    private static void SetText(Label label, string text, Color color)
    {
        SetText(label, text);
        if (label.TextColor != color)
            label.TextColor = color;
    }

    private void ShowLabel(Label label, int y)
    {
        Show(label);
        SetPosition(label, new Point(1, y));
    }

    private int ShowDecoratedName(List<ColoredLabel> labels, string name, ColoredGlyph glyph, int y)
    {
        int width = ContainedScreen.Width;
        List<string> rows = name.SplitElegantly(width - 4);
        ColoredString symbol = new ColoredString(new ColoredGlyphBase[] { glyph });
        for (int i = 0; i < rows.Count; i++)
        {
            if (i == labels.Count)
            {
                ColoredLabel newLabel = new ColoredLabel(width) { Alignment = HorizontalAlignment.Center, FocusOnMouseClick = false };
                ContainedScreen.GetSadComponent<ControlHost>().Add(newLabel);
                labels.Add(newLabel);
            }

            ColoredString text = new ColoredString(rows[i], Color.White, Color.Transparent);
            if (i == 0)
                text = symbol + new ColoredString(" ") + text;
            if (i == rows.Count - 1)
                text = text + new ColoredString(" ") + symbol;

            ColoredLabel label = labels[i];
            if (label.DisplayText is null || label.DisplayText.String != text.String ||
                !label.DisplayText[0].Matches(text[0]) || !label.DisplayText[text.Length - 1].Matches(text[text.Length - 1]))
            {
                label.Surface.Clear();
                label.DisplayText = text;
            }

            Show(label);
            SetPosition(label, new Point(0, y++));
        }

        return y;
    }

    private void ShowCharacterLabel(Label label, int y)
    {
        HorizontalAlignment alignment = _currentTile.HasValue ? HorizontalAlignment.Center : HorizontalAlignment.Left;
        if (label.Alignment != alignment)
        {
            label.Alignment = alignment;
            label.IsDirty = true;
        }
        ShowLabel(label, y);
    }

    private void UpdateResourceBar(CharacterResource resource, int currentValue, int maxValue, int y)
    {
        ProgressBar bar = _resourceBars[resource];
        Show(bar);
        string text = $"{currentValue}/{maxValue}";
        if (bar.DisplayText != text)
            bar.DisplayText = text;
        float progress = currentValue / (float)maxValue;
        if (bar.Progress != progress)
            bar.Progress = progress;
        SetPosition(bar, new Point(bar.Position.X, y));
        Show(_resourceLabels[resource]);
        SetPosition(_resourceLabels[resource], new Point(_resourceLabels[resource].Position.X, y));
    }

    public void UpdateView()
    {
        _shown.Clear();

        int y = 1;
        string title = GameTexts.Instance.Get(_gatheringPreview is not null ? "ui-gather-title" : _currentTile.HasValue ? "ui-look-title" : "ui-character-title");
        if (Title != title)
            SetTitle(title);

        if (_currentTile is Tile tile)
        {
            TileIdentity identity = GameIdentities.Instance.TileIdentityProvider.Get(tile);
            string tileName = tile is Tile.ClosedDoor or Tile.ClosedWoodenDoor
                ? identity.Name + " " + GameTexts.Instance.Get("ui-shop-hours-closed") : identity.Name;
            y = ShowDecoratedName(_tileNameLabels, tileName, identity.GetGlyph(), y);
            if (_currentItemCount is int count && count > 0)
            {
                SetText(_itemCountLabel, GameTexts.Instance.Get("ui-look-items", ("count", count)));
                ShowLabel(_itemCountLabel, y++);
            }
        }

        if (_currentInhabitant is null)
            UpdateViewWithNullInhabitant(y);
        else
        {
            y = UpdateViewWithInhabitant(_currentInhabitant, y);
            if (_currentInhabitant is Character character)
                y = UpdateViewWithCharacter(character, y + 1);
        }

        UpdateAttackPreview(y + 1);

        UpdateTimeMode();
        UpdateTurn();
        HideTheOnesNotShown();
    }

    private void UpdateTimeMode()
    {
        TimeModeIdentity identity = GameIdentities.Instance.TimeModeIdentityProvider.Get(_world.TimeMode);
        SetText(_timeModeLabel, identity.Name, identity.Color);
        SetVisible(_timeModeLabel, true);
        SetText(_speedLabel, GameTexts.Instance.Get("ui-speed", ("speed", _world.Speed)));
        SetVisible(_speedLabel, true);
    }

    //With other players, the line over the time mode tells whose turn it is, in the colour of that player, or that the game waits.
    //In continuous time there are no turns: it tells, also playing alone, that an action waits for the tick.
    //Once every player is dead there is no turn, and there may be nobody left in the queue.
    private void UpdateTurn()
    {
        if (_world.AllPlayersDead)
            return;

        bool hasOtherPlayers = _world.Players.Count > 1;
        if (hasOtherPlayers && _isWaiting())
        {
            SetText(_turnLabel, GameTexts.Instance.Get("ui-turn-waiting"), Color.White);
            Show(_turnLabel);
            return;
        }

        if (_world.TimeMode is TimeMode.Continuous)
        {
            if (!_isActionQueued())
                return;

            SetText(_turnLabel, GameTexts.Instance.Get("ui-turn-queued"), Color.White);
            Show(_turnLabel);
            return;
        }

        if (!hasOtherPlayers)
            return;

        if (_world.CurrentCharacter() is not PlayerCharacter player)
            return;

        SetText(_turnLabel, player == _hero ? GameTexts.Instance.Get("ui-turn-hero") : GameTexts.Instance.Get("ui-turn-player", ("player", player.Name)),
                GameIdentities.Instance.PlayerIdentityProvider.GetColor(PlayerIdentityProvider.GetSlot(_world, player)));
        Show(_turnLabel);
    }

    private void UpdateViewWithNullInhabitant(int y)
    {
        SetText(_nameLabel, GameTexts.Instance.Get(_currentTile.HasValue ? "ui-look-no-inhabitant" : "ui-character-none"));
        ShowLabel(_nameLabel, y);
    }

    private int UpdateViewWithInhabitant(TileInhabitant inhabitant, int y)
    {
        TileInhabitantIdentity inhabitantIdentity = GameIdentities.Instance.TileInhabitantIdentityProvider.Get(inhabitant);
        string name = inhabitant is Character ? inhabitantIdentity.GetFullName(inhabitant) : inhabitantIdentity.Name;
        if (_currentTile.HasValue)
        {
            ColoredGlyph glyph = inhabitantIdentity.GetGlyph();
            if (inhabitant is PlayerCharacter player)
            {
                int slot = PlayerIdentityProvider.GetSlot(_world, player);
                if (slot >= 0)
                    glyph = GameIdentities.Instance.PlayerIdentityProvider.GetGlyph(inhabitantIdentity, slot, true);
            }

            return ShowDecoratedName(_inhabitantNameLabels, name, glyph, y);
        }

        SetText(_nameLabel, name);
        ShowLabel(_nameLabel, y);
        return y + 1;
    }

    private int UpdateViewWithCharacter(Character character, int y)
    {
        foreach (CharacterResource resource in Enum.GetValues(typeof(CharacterResource)))
        {

            //Only the player consumes food.
            if (character.GetResourceMaxValue(resource) == 0 || (resource is CharacterResource.Food && character is not PlayerCharacter))
                continue;
            UpdateResourceBar(resource, character.GetResourceCurrentValue(resource), character.GetResourceMaxValue(resource), y);
            y += 2;
        }

        foreach (CharacterFaction faction in Enum.GetValues<CharacterFaction>().Where(character.HasFaction))
        {
            ShowCharacterLabel(_factionLabels[faction], y);
            y++;
        }

        if (character.IsHostileTo(_hero, _world))
        {
            ShowCharacterLabel(_hostileLabel, y);
            y++;
        }

        if (character is PlayerCharacter player)
        {
            if (player.IsDead)
            {
                ShowCharacterLabel(_deadLabel, y);
                y++;
            }

            if (_isAway(player))
                ShowCharacterLabel(_awayLabel, y++);
        }

        int buffIndex = 0;
        foreach (var buff in character.Buffs)
        {
            if (y >= _speedLabel.Position.Y) break;
            if (buffIndex == _buffLabels.Count)
                _buffLabels.Add(CreateLabel(ContainedScreen.GetSadComponent<ControlHost>(), Color.Cyan, string.Empty));
            string key = buff switch
            {
                ConsoleRoguelike.GameRules.Characters.Buffs.StealthBuff => "ui-buff-stealth",
                ConsoleRoguelike.GameRules.Characters.Buffs.EvasionBuff => "ui-buff-evasion",
                ConsoleRoguelike.GameRules.Characters.Buffs.CloakOfShadowsBuff => "ui-buff-cloak",
                ConsoleRoguelike.GameRules.Characters.Buffs.BleedingBuff => "ui-buff-bleeding",
                ConsoleRoguelike.GameRules.Characters.Buffs.StunBuff => "ui-buff-stun",
                ConsoleRoguelike.GameRules.Characters.Buffs.StaggerBuff => "ui-buff-stagger",
                ConsoleRoguelike.GameRules.Characters.Buffs.HamstringBuff => "ui-buff-hamstring",
                ConsoleRoguelike.GameRules.Characters.Buffs.ParryBuff => "ui-buff-parry",
                _ => "ui-buff-adrenaline"
            };
            string text = GameTexts.Instance.Get(key);
            if (buff.ExpiresAtRound.HasValue) text += $" ({Math.Max(0, buff.ExpiresAtRound.Value - _world.CurrentRound)})";
            if (buff is ConsoleRoguelike.GameRules.Characters.Buffs.TurnBuff turnBuff)
                text += $" ({turnBuff.TurnsRemaining})";
            if (buff is ConsoleRoguelike.GameRules.Characters.Buffs.BleedingBuff bleeding)
                text += $" x{bleeding.Stacks}";
            Label label = _buffLabels[buffIndex++];
            SetText(label, text);
            ShowLabel(label, y++);
        }
        return y;
    }

    private void UpdateAttackPreview(int y)
    {
        List<string> rows = new List<string>();
        if (_gatheringPreview is not null)
            rows.AddRange(_gatheringPreview.SelectMany(x => x.SplitElegantly(22)));
        else if (_currentInhabitant is ResourceNode)
            rows.Add(GameTexts.Instance.Get("ui-gather-hint"));
        else if (_attackError is not null)
            rows.AddRange(_attackError.SplitElegantly(22));
        else if (_attackPredictions is not null)
        {
            foreach (AttackPrediction prediction in _attackPredictions)
            {
                if (_attackPredictions.Count > 1)
                    rows.Add(GameTexts.Instance.Get(rows.Count == 0 ? "ui-attack-preview-first" : "ui-attack-preview-second"));
                string hit = GameTexts.Instance.FormatDecimal(prediction.HitChance, "0.#");
                string crit = GameTexts.Instance.FormatDecimal(prediction.CritChance, "0.#");
                rows.Add(GameTexts.Instance.Get("ui-attack-preview-chances", ("hit", hit), ("crit", crit)));
                rows.Add(GameTexts.Instance.Get("ui-attack-preview-damage", ("expectedDamage", prediction.ExpectedDamage)));
                if (prediction.CritChance > 0)
                    rows.Add(GameTexts.Instance.Get("ui-attack-preview-critical-damage", ("damage", prediction.CriticalDamage)));
                if (prediction.ParryChance > 0 || prediction.BlockChance > 0)
                    rows.Add(GameTexts.Instance.Get("ui-attack-preview-defense", ("parry", GameTexts.Instance.FormatDecimal(prediction.ParryChance, "0.#")), ("block", GameTexts.Instance.FormatDecimal(prediction.BlockChance, "0.#"))));
            }
        }

        for (int i = 0; i < rows.Count && y < _speedLabel.Position.Y; i++, y++)
        {
            if (i == _attackLabels.Count)
                _attackLabels.Add(CreateLabel(ContainedScreen.GetSadComponent<ControlHost>(), Color.Yellow, string.Empty));
            Label label = _attackLabels[i];
            SetText(label, rows[i]);
            ShowLabel(label, y);
        }
    }
}
