using ConsoleRoguelike.Application.Utils;
using ConsoleRoguelike.GameRules.Characters.Abilities;

namespace ConsoleRoguelike.Application.Screens.Main;

public class AbilityBarScreen : ScreenSurface
{
    private readonly RootScreen _root;
    private readonly int _slotWidth;
    private int _hoveredSlot = -1;
    public event Action<string> OnAbilityHover;
    private readonly (CharacterAbility Ability, bool Ready, bool Targeting, int Cooldown)?[] _drawnSlots = new (CharacterAbility, bool, bool, int)?[9];

    public AbilityBarScreen(int width, RootScreen root) : base(width, 6)
    {
        _root = root;
        _slotWidth = width / 3;
        UseMouse = true;
        UseKeyboard = false;
        FocusOnMouseClick = false;
        MouseMove += (_, args) =>
        {
            int column = args.CellPosition.X / _slotWidth;
            _hoveredSlot = args.IsOnScreenObject && column < 3 ? args.CellPosition.Y / 2 * 3 + column : -1;
            UpdateHover();
        };
        MouseExit += (_, _) =>
        {
            _hoveredSlot = -1;
            UpdateHover();
        };
        MouseButtonClicked += (_, args) =>
        {
            Point cell = args.CellPosition;
            int column = cell.X / _slotWidth;
            int slot = cell.Y / 2 * 3 + column;
            if (args.IsOnScreenObject && column < 3 && slot >= 0 && slot < 9 && _root.ActiveScreen == _root.MainScreen &&
                _root.MainScreen.State is States.DefaultState && !_root.IsInputBlocked &&
                _root.AbilityBindings.Get(slot) is CharacterAbility ability)
                _root.ActivateAbility(ability);
        };
    }

    private void UpdateHover()
    {
        CharacterAbility ability = _hoveredSlot is >= 0 and < 9 ? _root.AbilityBindings.Get(_hoveredSlot) : null;
        string text = ability is null ? null : GameIdentities.Instance.AbilityIdentityProvider.Get(ability).Name;
        if (ability is ActiveAbility active && !_root.AbilityBindings.CanActivate(ability))
        {
            string status = !_root.Session.Hero.HasEnoughSkill(ability)
                ? GameTexts.Instance.Get("ui-ability-level-required", ("level", ability.MinimumSkillRequired))
                : !_root.Session.Hero.HasEnoughResources(active.AbilityCosts)
                    ? GameTexts.Instance.Get("ui-ability-not-enough-resources")
                    : GameTexts.Instance.Get("ui-ability-cooldown-remaining", ("rounds", _root.Session.Hero.GetAbilityCooldown(ability, _root.World.CurrentRound)));
            text += $" - {status}";
        }
        OnAbilityHover?.Invoke(text);
    }

    public void Refresh()
    {
        for (int slot = 0; slot < 9; slot++)
        {
            CharacterAbility ability = _root.AbilityBindings.Get(slot);
            int x = slot % 3 * _slotWidth;
            int y = slot / 3 * 2;
            bool ready = _root.AbilityBindings.CanActivate(ability);
            Color color = ready ? Color.White : Color.Gray;
            bool targeting = _root.MainScreen.State is States.TileTargetAbilityState target && ReferenceEquals(target.Ability, ability);
            int cooldown = ability is null ? 0 : _root.Session.Hero.GetAbilityCooldown(ability, _root.World.CurrentRound);
            var visual = (ability, ready, targeting, cooldown);
            if (_drawnSlots[slot] == visual)
                continue;
            _drawnSlots[slot] = visual;

            this.Print(x, y, new string(' ', _slotWidth));
            this.Print(x, y + 1, new string(' ', _slotWidth));
            this.Print(x, y, $"[{slot + 1}]", targeting ? Color.Yellow : Color.White);
            if (slot % 3 != 2)
            {
                this.SetCellAppearance(x + _slotWidth - 1, y, new ColoredGlyph(Color.DarkGray, Color.Black, 179));
                this.SetCellAppearance(x + _slotWidth - 1, y + 1, new ColoredGlyph(Color.DarkGray, Color.Black, 179));
            }
            if (ability is null)
                continue;
            var identity = GameIdentities.Instance.AbilityIdentityProvider.Get(ability);
            var skill = GameIdentities.Instance.SkillIdentityProvider.Get(ability.ParentSkill);
            this.SetCellAppearance(x + 4, y, new ColoredGlyph(ready ? (identity.Glyph.HasValue ? identity.GlyphColor : skill.BrightColor) : Color.Gray,
                Color.Black, identity.Glyph ?? skill.Symbol));
            if (cooldown > 0)
                this.Print(x + 6, y, cooldown.ToString(), Color.Yellow);
            this.Print(x, y + 1, new ColoredString(identity.Name, color, Color.Black).Fit(_slotWidth - 1));
        }
    }
}
