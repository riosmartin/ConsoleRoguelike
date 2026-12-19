using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Skills;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Screens.Skills;

[Collection(SadConsoleCollection.Name)]
public class SkillsScreenTests
{
    private readonly World _world;
    private readonly RootScreen _root;
    private readonly SkillsScreen _screen;
    private readonly SkillsListScreen _list;

    public SkillsScreenTests()
    {
        _world = new TestWorldBuilder().Build();
        _root = GameScreens.Create(_world);
        _root.OpenSkillsScreen();
        _screen = _root.SkillsScreen;
        _list = _screen.ContainedScreen.Children.OfType<SkillsListScreen>().Single();
    }

    private bool Press(Keys key)
    {
        return _screen.ProcessKeyboard(KeyboardInput.Press(key));
    }

    [Fact]
    public void CooldownLabelsUpdateWhileSkillsScreenIsOpen()
    {
        var ability = new ConsoleRoguelike.Demo.Skills.Abilities.GreenMagic.BerrycraftAbility();
        ListSurfaces.ToggleRow(_list, 2);
        Assert.Contains("[CD:5]", ScreenText.All(_list));
        _root.Session.Hero.StartAbilityCooldown(ability, _world.CurrentRound);
        _root.OnWorldUpdated();
        Assert.Contains("[CD:5, 5 remaining]", ScreenText.All(_list));
        _world.AdvanceRounds(2, new EventBag());
        _root.OnWorldUpdated();
        Assert.Contains("[CD:5, 3 remaining]", ScreenText.All(_list));
        _world.AdvanceRounds(3, new EventBag());
        _root.OnWorldUpdated();
        Assert.Contains("[CD:5]", ScreenText.All(_list));
    }
    [Fact]
    public void SetAbilities_ListsEverySkillWithTheHeroLevel()
    {
        List<string> lines = ScreenText.Lines(_list);

        Assert.Equal(Enum.GetValues<CharacterSkill>().Length, lines.Count(x => x.StartsWith("[0]")));
        Assert.Contains("Total Skill lvl : 0", lines);
    }

    [Fact]
    public void SelectingASkill_ShowsItsDetails()
    {
        ListSurfaces.ClickRow(_list, 0);

        List<string> lines = ScreenText.Lines(_screen);
        Assert.Contains("Red Magic", lines);
        Assert.Contains("[Trained By]", lines);
        Assert.Contains("[Each level grants]", lines);
        Assert.Contains("Current level : 0", lines);
    }

    [Fact]
    public void RefreshSkills_UpdatesXpAndLevelWithoutLosingSelection()
    {
        ListSurfaces.ClickRow(_list, 0);
        _root.Session.Hero.AddSkillXp(CharacterSkill.RedMagic, 16, new EventBag());
        _root.OnWorldUpdated();
        Assert.Contains("Current XP : 20%", ScreenText.Lines(_screen));

        _root.Session.Hero.AddSkillXp(CharacterSkill.RedMagic, 64, new EventBag());
        _root.OnWorldUpdated();
        Assert.Contains("Current level : 1", ScreenText.Lines(_screen));
        Assert.Contains("Current XP : 0%", ScreenText.Lines(_screen));

        _root.Session.Hero.AddSkillXp(CharacterSkill.RedMagic, 50000, new EventBag());
        _root.OnWorldUpdated();
        Assert.Contains("Current level : 100", ScreenText.Lines(_screen));
        Assert.Contains("Mastered", ScreenText.Lines(_screen));
    }

    [Fact]
    public void SelectingAnAbility_ShowsHowToCastIt()
    {
        ListSurfaces.ToggleRow(_list, 2);

        ListSurfaces.ClickRow(_list, 3);

        List<string> lines = ScreenText.Lines(_screen);
        Assert.Contains("[Cast]", lines);
        Assert.Contains(lines, x => x.Contains("Berrycraft") || x.Contains("[F] Cast on self") || x.Contains("Not enough resources to cast"));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(3)]
    public void F_CannotCastAnAbilityBelowItsSkillRequirement(int skillRow)
    {
        ListSurfaces.ToggleRow(_list, skillRow);
        ListSurfaces.ClickRow(_list, skillRow + 1);

        Press(Keys.F);

        Assert.Same(_screen, _root.ActiveScreen);
        Assert.Null(_root.Session.Hero.GetAction(_world));
    }

    [Fact]
    public void SelectingAnAbilityTheHeroCanCast_OffersToCastIt()
    {
        _world.Players[0].AlterBonusSkill(CharacterSkill.GreenMagic, 10, new EventBag());
        _world.Players[0].AlterResourceCurrentValue(CharacterResource.GreenMana, 10, new EventBag());
        ListSurfaces.ToggleRow(_list, 2);

        ListSurfaces.ClickRow(_list, 3);

        Assert.Contains("[F] Cast on self", ScreenText.Lines(_screen));
    }

    [Fact]
    public void Unselecting_ShowsTheEmptyDetails()
    {
        ListSurfaces.ClickRow(_list, 0);
        string selected = ScreenText.All(_screen);

        ListSurfaces.ClickRow(_list, 0);

        Assert.NotEqual(selected, ScreenText.All(_screen));
        Assert.DoesNotContain("[Trained By]", ScreenText.Lines(_screen));
    }

    [Fact]
    public void F_WithASkillSelected_IsNotHandled()
    {
        ListSurfaces.ClickRow(_list, 0);

        Assert.False(Press(Keys.F));
        Assert.Same(_screen, _root.ActiveScreen);
    }

    [Fact]
    public void F_WithNothingSelected_IsNotHandled()
    {
        Assert.False(Press(Keys.F));
    }

    [Theory]
    [InlineData(Keys.W)]
    [InlineData(Keys.Up)]
    [InlineData(Keys.S)]
    [InlineData(Keys.Down)]
    public void ScrollKeys_AreHandled(Keys key)
    {
        Assert.True(Press(key));
    }

    [Theory]
    [InlineData(Keys.Q)]
    [InlineData(Keys.Escape)]
    public void CloseKeys_ReturnToTheMainScreen(Keys key)
    {
        Assert.True(Press(key));

        Assert.Same(_root.MainScreen, _root.ActiveScreen);
    }

    [Theory]
    [InlineData(CharacterSkill.RedMagic, CharacterResource.RedMana, 0, "[F] Cast on tile")]
    [InlineData(CharacterSkill.BlackMagic, CharacterResource.BlackMana, 3, "[F] Cast on item")]
    public void SelectingACastableAbility_OffersItsTargetKind(CharacterSkill skill, CharacterResource mana, int skillRow, string expected)
    {
        _world.Players[0].AlterBonusSkill(skill, 50, new EventBag());
        _world.Players[0].AlterResourceCurrentValue(mana, 50, new EventBag());
        ListSurfaces.ToggleRow(_list, skillRow);

        ListSurfaces.ClickRow(_list, skillRow + 1);

        Assert.Contains(expected, ScreenText.Lines(_screen));
    }

    [Fact]
    public void SelectingAnAbilityWithoutTheResources_SaysItCannotBeCast()
    {
        _world.Players[0].AlterBonusSkill(CharacterSkill.GreenMagic, 50, new EventBag());
        ListSurfaces.ToggleRow(_list, 2);

        ListSurfaces.ClickRow(_list, 3);

        Assert.Contains("Not enough resources to cast", ScreenText.Lines(_screen));
    }

    [Fact]
    public void Reopened_AfterSelectingAnAbility_DoesNotCastIt()
    {
        _world.Players[0].AlterBonusSkill(CharacterSkill.GreenMagic, 10, new EventBag());
        ListSurfaces.ToggleRow(_list, 2);
        ListSurfaces.ClickRow(_list, 3);

        _root.OpenSkillsScreen();

        Press(Keys.F);
        Assert.Same(_screen, _root.ActiveScreen);
        Assert.Null(_root.Session.Hero.GetAction(_world));
    }
}
