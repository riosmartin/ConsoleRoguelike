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
    private readonly SkillsListScreen _skillsListScreen;
    private readonly ListDetailsScreen<SkillWithAbilities, CharacterAbility> _skillsDetailsScreen;
    private CharacterAbility _selectedAbility;
    public SkillsScreen(World world, PlayerCharacter hero) : base("", new ScreenSurface(RootScreen.ScreenSize.X - 4, RootScreen.ScreenSize.Y - 2))
    {
        _world = world;
        UseMouse = false;

        _skillsListScreen = new SkillsListScreen(RootScreen.ScreenSize.X - 62, 41, hero);

        List<ElementDetailsWriter<CharacterAbility>> abilityWriters = new List<ElementDetailsWriter<CharacterAbility>>()
        {
            new AbilityDetailsWriter(),
            new AbilityActionsWriter(),
        };

        List<ElementDetailsWriter<SkillWithAbilities>> parentWriters = new List<ElementDetailsWriter<SkillWithAbilities>>()
        {
            new SkillDetailsWriter(),
        };

        _skillsDetailsScreen = new ListDetailsScreen<SkillWithAbilities, CharacterAbility>(49, 41, parentWriters, abilityWriters, null, null, hero, world);
        _skillsDetailsScreen.Position = new Point(_skillsListScreen.Width + 1, 0);

        _skillsListScreen.OnSelectedRowsUpdated += OnSelectionUpdated;

        ContainedScreen.Children.Add(_skillsDetailsScreen);
        ContainedScreen.Children.Add(_skillsListScreen);
    }

    public void SetAbilities(CharacterAbilities characterAbilities)
    {
        _skillsListScreen.SetAbilities(characterAbilities.GetAllAbilities());
    }

    public void OnSelectionUpdated(List<SkillWithAbilities> selectedSkillWithAbilities, List<CharacterAbility> selectedAbilities)
    {
        _selectedAbility = null;
        if (selectedSkillWithAbilities.Count == 0 && selectedAbilities.Count == 0)
            _skillsDetailsScreen.PrintNullSelection();
        else if (selectedSkillWithAbilities.Count == 0 && selectedAbilities.Count == 1)
        {
            _skillsDetailsScreen.PrintChild(selectedAbilities.First());
            _selectedAbility = selectedAbilities.First();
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
        if (keyboard.IsKeyPressed(Keys.Escape) || keyboard.IsKeyPressed(Keys.Q))
        {
            Close();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.W) || keyboard.IsKeyPressed(Keys.Up))
        {
            _skillsListScreen.ScrollUp();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.S) || keyboard.IsKeyPressed(Keys.Down))
        {
            _skillsListScreen.ScrollDown();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.F))
        {
            if (_selectedAbility is not null && _selectedAbility is ActiveAbility)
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
