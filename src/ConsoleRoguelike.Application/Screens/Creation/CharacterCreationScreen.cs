using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Menus;
using ConsoleRoguelike.Application.Screens.Skills;
using ConsoleRoguelike.Application.Screens.Skills.Details;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Creation;
using ConsoleRoguelike.GameRules.Characters.Skills;
using SadConsole.Input;
using SadConsole.UI.Controls;

namespace ConsoleRoguelike.Application.Screens.Creation;

public class CharacterCreationScreen : BaseMenuScreen
{
    private static readonly string[] TabNameKeys = { "creation-tab-overview", "creation-tab-skills", "creation-tab-equipment", "creation-tab-create" };
    private const int ContentTop = 3;
    private const int ListHeight = 32;
    private const int ActionsTop = 37;

    private readonly CharacterDraft _draft;
    private readonly ButtonBox[] _tabs;
    private readonly CreationOverview _overview;
    private readonly ScreenObject _skillsPanel = new();
    private readonly SkillsListScreen _skills;
    private readonly StarterEquipment _equipment;
    private readonly Label _summary;
    private readonly Button _less;
    private readonly Button _more;
    private readonly Button _trade;
    private readonly Button _back;
    private readonly TextBox _name;
    private readonly Label _nameTitle;
    private readonly ButtonBox _create;
    private readonly Dictionary<ControlBase, Action> _actions = new();
    private SkillWithAbilities _selectedSkill;
    private int _tab;
    private bool _confirmingCancel;

    public event Action<CharacterBuild> Submitted;
    public event Action Cancelled;
    public bool IsSubmitting { get; private set; }

    public CharacterCreationScreen(CharacterDraft draft, CharacterAbilities abilities, ConsoleRoguelike.GameRules.Crafting.CraftingRecipes recipes = null) : base(GameTexts.Instance.Get("creation-title"))
    {
        _draft = draft;
        int tabWidth = ContainedScreen.Width / TabNameKeys.Length;
        _tabs = TabNameKeys.Select((nameKey, index) =>
        {
            ButtonBox button = new ButtonBox(tabWidth, 3) { Text = GameTexts.Instance.Get(nameKey), Position = new Point(index * tabWidth, 0) };
            button.Click += (_, _) => ShowTab(index);
            _controls.Add(button);
            return button;
        }).ToArray();

        _nameTitle = AddLabel(GameTexts.Instance.Get("creation-name"), 16, Color.White);
        _name = new TextBox(ButtonWidth)
        {
            MaxLength = CharacterDraft.MaxNameLength,
            Text = draft.Hero.Name[..Math.Min(draft.Hero.Name.Length, CharacterDraft.MaxNameLength)],
            Position = new Point(CenterX - ButtonWidth / 2, 18),
        };
        _name.CaretPosition = _name.Text.Length;
        _controls.Add(_name);
        _create = AddButton(GameTexts.Instance.Get("creation-create"), 21, Submit);
        _actions.Add(_create, Submit);
        _name.TextChanged += (_, _) => _draft.TrySetName(_name.Text);

        _overview = new CreationOverview(draft, ListHeight);
        _skills = new SkillsListScreen(98, ListHeight, draft.Hero);
        ListDetailsScreen<SkillWithAbilities, SkillUnlock> details = new(49, ListHeight,
            new() { new SkillDetailsWriter() }, new() { new AbilityDetailsWriter() }, null, null, draft.Hero, null);
        details.Position = new Point(_skills.Width + 1, 0);
        _skillsPanel.Children.Add(details);
        _skillsPanel.Children.Add(_skills);
        _skills.OnSelectedRowsUpdated += (skills, children) =>
        {
            _selectedSkill = skills.FirstOrDefault();
            if (_selectedSkill is not null)
                details.PrintParent(_selectedSkill);
            else if (children.Count == 1)
                details.PrintChild(children[0]);
            else
                details.PrintNullSelection();
        };
        _skills.SetAbilities(abilities.GetAllAbilities(), recipes);
        _skills.SelectVisibleRow(0);

        _equipment = new StarterEquipment(draft, ListHeight);
        foreach (ScreenObject panel in new ScreenObject[] { _overview, _skillsPanel, _equipment })
        {
            panel.Position = new Point(0, ContentTop * ContainedScreen.FontSize.Y);
            ContainedScreen.Children.Add(panel);
        }

        _less = AddAction(3, 7, "[-]", () => Adjust(-1));
        _more = AddAction(11, 7, "[+]", () => Adjust(1));
        _trade = AddAction(20, 14, GameTexts.Instance.Get("ui-buy"), Trade);
        _back = AddAction(ContainedScreen.Width - 22, 20, GameTexts.Instance.Get("menu-back"), Back);
        _summary = new Label(ContainedScreen.Width - 60) { Position = new Point(36, ActionsTop), TextColor = Color.AnsiYellowBright };
        _controls.Add(_summary);
        _equipment.ModeChanged += () =>
        {
            ResetStatus();
            RefreshSummary();
        };
        ShowTab(0);
    }

    private Button AddAction(int x, int width, string text, Action action)
    {
        Button button = new Button(width) { Text = text, Position = new Point(x, ActionsTop) };
        button.Click += (_, _) => action();
        _controls.Add(button);
        _actions.Add(button, action);
        return button;
    }

    private void ShowTab(int tab)
    {
        if (IsSubmitting)
            return;

        _tab = Math.Clamp(tab, 0, TabNameKeys.Length - 1);
        for (int i = 0; i < _tabs.Length; i++)
        {
            string name = GameTexts.Instance.Get(TabNameKeys[i]);
            _tabs[i].Text = i == _tab ? $"[ {name} ]" : name;
        }

        _overview.IsVisible = _tab == 0;
        _skillsPanel.IsVisible = _tab == 1;
        _equipment.IsVisible = _tab == 2;
        _name.IsVisible = _tab == 3;
        _create.IsVisible = _tab == 3;
        _less.IsVisible = _tab != 3;
        _more.IsVisible = _tab != 3;
        _trade.IsVisible = _tab == 2;
        _nameTitle.IsVisible = _tab == 3;
        _controls.FocusedControl = _tab == 3 ? _create : null;
        ResetStatus();
        if (_tab == 0)
            _overview.Refresh();
        RefreshSummary();
    }

    public override void Update(TimeSpan delta)
    {
        base.Update(delta);
        RefreshSummary();
    }

    private void RefreshSummary()
    {
        _summary.DisplayText = _tab switch
        {
            0 => GameTexts.Instance.Get("creation-attribute-points", ("points", _draft.AttributePoints), ("total", CharacterDraft.AttributeBudget)),
            1 => GameTexts.Instance.Get("creation-skill-points", ("points", _draft.SkillPoints), ("total", CharacterDraft.SkillBudget)),
            2 => GameTexts.Instance.Get("creation-trade-summary", ("gold", _draft.Hero.Gold), ("quantity", _equipment.Quantity),
                                        ("available", _equipment.Available), ("total", _equipment.Total)),
            _ => string.Empty,
        };
        _less.IsEnabled = _tab == 0 && _overview.SelectedAttribute.HasValue ||
                          _tab == 1 && _selectedSkill is not null || _tab == 2 && _equipment.Quantity > 1;
        _more.IsEnabled = _tab == 0 && _overview.SelectedAttribute.HasValue ||
                          _tab == 1 && _selectedSkill is not null || _tab == 2 && _equipment.Quantity < _equipment.Available;
        _trade.IsEnabled = _equipment.Quantity > 0;
        _trade.Text = GameTexts.Instance.Get(_equipment.Buying ? "ui-buy" : "ui-sell");
    }

    private void Adjust(int delta)
    {
        bool changed = _tab switch
        {
            0 when _overview.SelectedAttribute is { } attribute => _draft.TryAlterAttribute(attribute, delta),
            1 when _selectedSkill is not null => _draft.TryAlterSkill(_selectedSkill.Skill, delta),
            _ => false,
        };
        if (_tab == 2)
            _equipment.ChangeQuantity(delta);
        if (changed)
        {
            _overview.Refresh();
            _skills.RefreshSelection();
        }
        ResetStatus();
        RefreshSummary();
    }

    private void Trade()
    {
        string error = _equipment.Trade();
        ResetStatus();
        if (error is not null)
            SetStatus(error, Color.AnsiRedBright);
    }

    private void Submit()
    {
        if (IsSubmitting)
            return;
        if (!_draft.TrySetName(_name.Text))
        {
            _controls.FocusedControl = _name;
            SetStatus(GameTexts.Instance.Get("creation-name-invalid", ("max", CharacterDraft.MaxNameLength)), Color.AnsiRedBright);
            return;
        }
        IsSubmitting = true;
        _create.IsEnabled = false;
        _back.IsEnabled = false;
        SetStatus(GameTexts.Instance.Get("creation-creating"), Color.White);
        Submitted?.Invoke(_draft.CaptureBuild());
    }

    public void RejectSubmission(string error)
    {
        IsSubmitting = false;
        _create.IsEnabled = true;
        _back.IsEnabled = true;
        SetStatus(error, Color.AnsiRedBright);
    }

    private void Back()
    {
        if (IsSubmitting)
            return;
        if (_confirmingCancel)
        {
            Cancelled?.Invoke();
            return;
        }
        _confirmingCancel = true;
        _back.Text = GameTexts.Instance.Get("creation-discard");
        SetStatus(GameTexts.Instance.Get("creation-discard-question"), Color.Yellow);
    }

    private void ResetStatus()
    {
        _confirmingCancel = false;
        _back.Text = GameTexts.Instance.Get("menu-back");
        string controls = _tab switch
        {
            0 => GameTexts.Instance.Get("creation-keys-overview"),
            2 => GameTexts.Instance.Get("creation-keys-equipment"),
            1 => GameTexts.Instance.Get("creation-keys-skills"),
            _ => GameTexts.Instance.Get("creation-keys-create"),
        };
        SetStatus(controls, Color.Gray);
    }

    private void MoveFocus(int direction)
    {
        List<ControlBase> controls = new() { null };
        if (_tab == 3)
        {
            controls.Clear();
            controls.Add(_name);
            controls.Add(_create);
        }
        else
        {
            controls.Add(_less);
            controls.Add(_more);
            if (_tab == 2)
                controls.Add(_trade);
        }
        controls.Add(_back);
        controls.RemoveAll(x => x is not null && !x.IsEnabled);
        int current = controls.IndexOf(_controls.FocusedControl);
        _controls.FocusedControl = controls[(current + direction + controls.Count) % controls.Count];
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        if (IsSubmitting)
            return true;
        if (keyboard.IsKeyPressed(Keys.Tab))
        {
            int direction = keyboard.IsKeyDown(Keys.LeftShift) || keyboard.IsKeyDown(Keys.RightShift) ? -1 : 1;
            if (_tab == 0)
            {
                _controls.FocusedControl = null;
                _overview.MoveBetweenTables(direction);
            }
            else
                MoveFocus(direction);
            return true;
        }
        if (keyboard.IsKeyPressed(Keys.Escape))
        {
            if (_tab == 3 && _controls.FocusedControl == _name)
                _controls.FocusedControl = _create;
            else if (_confirmingCancel)
                ResetStatus();
            else
                Back();
            return true;
        }
        if (_tab == 3 && _controls.FocusedControl == _name)
        {
            if (keyboard.IsKeyPressed(Keys.Enter))
            {
                _controls.FocusedControl = _create;
                return true;
            }
            return _name.ProcessKeyboard(keyboard);
        }
        if (_confirmingCancel && keyboard.IsKeyPressed(Keys.Y))
        {
            Back();
            return true;
        }
        bool previousTab = keyboard.IsKeyPressed(Keys.Q);
        if (_tab == 2 && keyboard.IsKeyPressed(Keys.T))
        {
            _equipment.ToggleMode();
            return true;
        }
        if (previousTab || keyboard.IsKeyPressed(Keys.E))
        {
            int target = _tab + (previousTab ? -1 : 1);
            if (target >= 0 && target < TabNameKeys.Length)
                ShowTab(target);
            return true;
        }
        if (keyboard.IsKeyPressed(Keys.Enter) && ActivateFocused())
            return true;
        if (_tab == 3)
            return false;
        if (_tab == 2 && keyboard.IsKeyPressed(Keys.B))
        {
            Trade();
            return true;
        }
        bool left = keyboard.IsKeyPressed(Keys.Left) || keyboard.IsKeyPressed(Keys.A);
        if (left || keyboard.IsKeyPressed(Keys.Right) || keyboard.IsKeyPressed(Keys.D))
        {
            Adjust(left ? -1 : 1);
            return true;
        }
        return NavigateList(keyboard);
    }

    private bool ActivateFocused()
    {
        ControlBase focus = _controls.FocusedControl;
        if (focus is null || !_actions.TryGetValue(focus, out Action action))
            return false;
        if (focus.IsEnabled)
            action();
        return true;
    }

    private bool NavigateList(Keyboard keyboard)
    {
        bool up = keyboard.IsKeyPressed(Keys.Up) || keyboard.IsKeyPressed(Keys.W);
        if (up || keyboard.IsKeyPressed(Keys.Down) || keyboard.IsKeyPressed(Keys.S))
        {
            _controls.FocusedControl = null;
            int direction = up ? -1 : 1;
            if (_tab == 0) _overview.MoveSelection(direction);
            else if (_tab == 1) _skills.MoveSelection(direction);
            else _equipment.MoveSelection(direction);
            return true;
        }
        if (_tab == 0 || (!keyboard.IsKeyPressed(Keys.Space) && !keyboard.IsKeyPressed(Keys.Enter)))
            return false;
        if (_tab == 1) _skills.ExpandOrCollapseSelection();
        else _equipment.ExpandSelection();
        return true;
    }
}
