using ConsoleRoguelike.Application.Screens.Lists.Details;
using ConsoleRoguelike.Application.Screens.Skills.Details;
using ConsoleRoguelike.GameRules.Characters.Abilities;
using ConsoleRoguelike.GameRules.Characters.Skills;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Worlds;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Screens.Skills;

public class SkillsScreen : MarginContainer, TopLevelScreen
{
    public delegate void OnTileTargetAbilityCastEvent(TileTargetAbility ability);
    public event OnTileTargetAbilityCastEvent OnTileTargetAbilityCast;

    public delegate void OnSelfTargetAbilityCastEvent(SelfTargetAbility ability);
    public event OnSelfTargetAbilityCastEvent OnSelfTargetAbilityCast;

    public delegate void OnItemTargetAbilityCastEvent(ItemTargetAbility ability);
    public event OnItemTargetAbilityCastEvent OnItemTargetAbilityCast;

    public delegate void OnCloseSignalEvent();
    public event OnCloseSignalEvent OnCloseSignal;

    private readonly World _world;
    private readonly PlayerCharacter _hero;
    private readonly SkillsListScreen _skillsListScreen;
    private readonly ListDetailsScreen<SkillWithAbilities, SkillUnlock> _skillsDetailsScreen;
    private readonly AbilityBindings _bindings;
    private CharacterAbility _selectedAbility;
    private int[] _lastValues = Array.Empty<int>();
    public SkillsScreen(World world, PlayerCharacter hero, AbilityBindings bindings = null) : base("", new ScreenSurface(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2))
    {
        _world = world;
        _hero = hero;
        _bindings = bindings ?? new AbilityBindings(world, hero, new Localization.GameSettings());
        UseMouse = false;

        _skillsListScreen = new SkillsListScreen(RootScreen.ScreenSize.X - 62, 41, hero, world);

        List<ElementDetailsWriter<SkillUnlock>> abilityWriters = new List<ElementDetailsWriter<SkillUnlock>>()
        {
            new AbilityDetailsWriter(),
            new AbilityActionsWriter(_bindings),
        };

        List<ElementDetailsWriter<SkillWithAbilities>> parentWriters = new List<ElementDetailsWriter<SkillWithAbilities>>()
        {
            new SkillDetailsWriter(),
        };

        _skillsDetailsScreen = new ListDetailsScreen<SkillWithAbilities, SkillUnlock>(49, 41, parentWriters, abilityWriters, null, null, hero, world);
        _skillsDetailsScreen.Position = new Point(_skillsListScreen.Width + 1, 0);

        _skillsListScreen.OnSelectedRowsUpdated += OnSelectionUpdated;

        ContainedScreen.Children.Add(_skillsDetailsScreen);
        ContainedScreen.Children.Add(_skillsListScreen);
    }

    public void SetAbilities(CharacterAbilities characterAbilities)
    {
        _skillsListScreen.SetAbilities(characterAbilities.GetAllAbilities(), _world.Properties.CraftingRecipes);
        _lastValues = GetValues();
    }

    public void RefreshSkills()
    {
        int[] values = GetValues();
        if (_lastValues.SequenceEqual(values))
            return;

        _lastValues = values;
        _skillsListScreen.RefreshSelection();
    }

    private int[] GetValues()
    {
        return Enum.GetValues<CharacterSkill>().SelectMany(skill => new[] { BitConverter.SingleToInt32Bits(_hero.GetBaseSkill(skill)), _hero.GetBonusSkill(skill) })
            .Concat(Enum.GetValues<CharacterResource>().Select(_hero.GetResourceCurrentValue))
            .Concat(_world.Properties.CharacterAbilities.GetAllAbilities().Select(x => _hero.GetAbilityCooldown(x, _world.CurrentRound)))
            .Concat(_world.Properties.CraftingRecipes.GetAllRecipes().Select(x => _hero.KnowsRecipe(x) ? 1 : 0))
            .ToArray();
    }
    public void OnSelectionUpdated(List<SkillWithAbilities> selectedSkillWithAbilities, List<SkillUnlock> selectedAbilities)
    {
        _selectedAbility = null;
        if (selectedSkillWithAbilities.Count == 0 && selectedAbilities.Count == 0)
            _skillsDetailsScreen.PrintNullSelection();
        else if (selectedSkillWithAbilities.Count == 0 && selectedAbilities.Count == 1)
        {
            _skillsDetailsScreen.PrintChild(selectedAbilities.First());
            _selectedAbility = selectedAbilities.First().Ability;
        }
        else if (selectedSkillWithAbilities.Count == 1 && selectedAbilities.Count == 0)
            _skillsDetailsScreen.PrintParent(selectedSkillWithAbilities.First());
    }

    private void Close()
    {
        OnCloseSignal.Invoke();
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        int slot = _bindings.PressedSlot(keyboard);
        if (keyboard.IsKeyPressed(Keys.Escape) || keyboard.IsKeyPressed(Keys.Q))
        {
            Close();
            return true;
        }
        else if (_skillsListScreen.ProcessNavigation(keyboard))
        {
            return true;
        }
        else if (_selectedAbility is ActiveAbility && slot >= 0)
        {
            _bindings.Bind(slot, _selectedAbility);
            _skillsListScreen.RefreshSelection();
            return true;
        }
        else if (_selectedAbility is ActiveAbility && keyboard.IsKeyPressed(Keys.Delete))
        {
            _bindings.Clear(_selectedAbility);
            _skillsListScreen.RefreshSelection();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.F))
        {
            if (_bindings.CanActivate(_selectedAbility))
            {
                if (_selectedAbility is TileTargetAbility tileTargetAbility)
                {
                    OnTileTargetAbilityCast.Invoke(tileTargetAbility);
                    return true;
                }
                    
                if (_selectedAbility is SelfTargetAbility selfTargetAbility)
                {
                    OnSelfTargetAbilityCast.Invoke(selfTargetAbility);
                    return true;
                }

                if (_selectedAbility is ItemTargetAbility itemTargetAbility)
                {
                    OnItemTargetAbilityCast.Invoke(itemTargetAbility);
                    return true;
                }

            }
            
        }


        return false;
    }
}
