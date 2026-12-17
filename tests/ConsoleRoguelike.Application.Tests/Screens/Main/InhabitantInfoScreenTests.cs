using SadConsole.UI.Controls;
using SadConsole.UI;
using ConsoleRoguelike.Application.Screens.Main;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Inhabitants.Signposts;

namespace ConsoleRoguelike.Application.Tests.Screens.Main;

[Collection(SadConsoleCollection.Name)]
public class InhabitantInfoScreenTests
{
    private readonly Hero _hero = new Hero(Guid.NewGuid(), "Potamia", 100);
    private readonly World _world;

    public InhabitantInfoScreenTests()
    {
        HeadlessGameHost.Start();
        _world = new World(new List<PlayerCharacter> { _hero }, null);
    }

    [Fact]
    public void Constructor_NullInhabitant_Throws()
    {
        Assert.Throws<ArgumentException>(() => new InhabitantInfoScreen(30, 20, null, _hero, _world));
    }

    [Fact]
    public void Constructor_NullHero_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new InhabitantInfoScreen(30, 20, _hero, null, _world));
    }

    [Fact]
    public void Constructor_NullWorld_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => new InhabitantInfoScreen(30, 20, _hero, _hero, null));
    }

    [Fact]
    public void Character_ShowsItsNameAndEveryResourceItHas()
    {
        InhabitantInfoScreen screen = new InhabitantInfoScreen(30, 20, _hero, _hero, _world);
        _hero.AlterResourceCurrentValue(CharacterResource.Hp, -10, new EventBag());

        screen.SetInhabitant(_hero);

        List<string> lines = ScreenText.Lines(screen);
        Assert.Contains(lines, x => x.EndsWith("Potamia"));
        Assert.Contains("90/100", lines);
        Assert.Contains("100/100", lines);
        Assert.Equal(2, lines.Count(x => x.Contains('/')));
    }

    [Fact]
    public void NonPlayerCharacter_DoesNotShowItsFood()
    {
        InhabitantInfoScreen screen = new InhabitantInfoScreen(30, 20, _hero, _hero, _world);

        screen.SetInhabitant(new Citizen(Guid.NewGuid(), "Bob"));

        Assert.Equal(new[] { "100/100" }, ScreenText.Lines(screen).Where(x => x.Contains('/')));
    }

    [Fact]
    public void Character_WithMana_ShowsItsManaBar()
    {
        InhabitantInfoScreen screen = new InhabitantInfoScreen(30, 30, _hero, _hero, _world);
        _hero.AlterResourceMaxValue(CharacterResource.RedMana, 4, new EventBag());

        screen.SetInhabitant(_hero);

        Assert.Contains("0/4", ScreenText.Lines(screen));
    }

    [Fact]
    public void CharacterWithoutName_ShowsOnlyItsKind()
    {
        Citizen citizen = new Citizen(Guid.NewGuid(), string.Empty);
        InhabitantInfoScreen screen = new InhabitantInfoScreen(30, 20, _hero, _hero, _world);

        screen.SetInhabitant(citizen);

        Assert.DoesNotContain(ScreenText.Lines(screen), x => x.EndsWith(" "));
        Assert.Equal(GameIdentitiesName(citizen), ScreenText.Lines(screen)[1]);
    }

    [Fact]
    public void Character_ShowsOnlyItsFactions()
    {
        Citizen forestRobber = new Citizen(Guid.NewGuid(), "Robber");
        forestRobber.RemoveFaction(CharacterFaction.Citizen);
        forestRobber.AddFaction(CharacterFaction.Criminal);
        forestRobber.AddFaction(CharacterFaction.Wilderness);
        InhabitantInfoScreen screen = new InhabitantInfoScreen(30, 20, _hero, _hero, _world);

        screen.SetInhabitant(forestRobber);

        List<string> lines = ScreenText.Lines(screen);
        Assert.Equal(lines.IndexOf("Wilderness") + 1, lines.IndexOf("Criminal"));
        Assert.Contains("Wilderness", lines);
        Assert.DoesNotContain("Citizen", lines);
        Assert.DoesNotContain("Player", lines);
        Assert.DoesNotContain("Hostile", lines);
    }

    [Fact]
    public void Character_HostileToTheHero_IsShownAsHostile()
    {
        Citizen citizen = new Citizen(Guid.NewGuid(), "Bob");
        InhabitantInfoScreen screen = new InhabitantInfoScreen(30, 20, _hero, _hero, _world);
        citizen.BecomeHostileTo(_hero, new EventBag());

        screen.SetInhabitant(citizen);

        Assert.Contains("Hostile", ScreenText.Lines(screen));
    }

    [Fact]
    public void Guard_WhenTheCitizensAreHostileToThePlayer_IsShownAsHostile()
    {
        Guard guard = new Guard(Guid.NewGuid(), "Tom");
        InhabitantInfoScreen screen = new InhabitantInfoScreen(30, 20, _hero, _hero, _world);
        screen.SetInhabitant(guard);
        Assert.DoesNotContain("Hostile", ScreenText.Lines(screen));

        _world.SetFactionHostility(CharacterFaction.Citizen, CharacterFaction.Player, new EventBag());
        screen.UpdateView();

        Assert.Contains("Hostile", ScreenText.Lines(screen));
    }

    [Fact]
    public void Character_HostileToSomeoneElse_IsNotShownAsHostile()
    {
        Citizen citizen = new Citizen(Guid.NewGuid(), "Bob");
        InhabitantInfoScreen screen = new InhabitantInfoScreen(30, 20, _hero, _hero, _world);
        citizen.BecomeHostileTo(new Citizen(Guid.NewGuid(), "Eve"), new EventBag());

        screen.SetInhabitant(citizen);

        Assert.DoesNotContain("Hostile", ScreenText.Lines(screen));
    }

    [Fact]
    public void NonCharacterInhabitant_AfterAHostileCharacter_HidesItsFactionsAndHostility()
    {
        Citizen citizen = new Citizen(Guid.NewGuid(), "Bob");
        InhabitantInfoScreen screen = new InhabitantInfoScreen(30, 20, _hero, _hero, _world);
        citizen.BecomeHostileTo(_hero, new EventBag());
        screen.SetInhabitant(citizen);

        screen.SetInhabitant(new Signpost(Guid.NewGuid(), SignpostMessage.RickardsArmory));

        Assert.DoesNotContain(ScreenText.Lines(screen), x => x is "Citizen" or "Hostile");
    }

    [Fact]
    public void NonCharacterInhabitant_ShowsOnlyItsName()
    {
        Signpost signpost = new Signpost(Guid.NewGuid(), SignpostMessage.RickardsArmory);
        InhabitantInfoScreen screen = new InhabitantInfoScreen(30, 20, _hero, _hero, _world);

        screen.SetInhabitant(signpost);

        List<string> lines = ScreenText.Lines(screen);
        Assert.Contains(GameIdentitiesName(signpost), lines);
        Assert.DoesNotContain(lines, x => x.Contains('/'));
    }

    [Fact]
    public void NoInhabitant_ShowsThatNothingIsSelected()
    {
        InhabitantInfoScreen screen = new InhabitantInfoScreen(30, 20, _hero, _hero, _world);

        screen.SetInhabitant(null);

        Assert.Contains("No target selected", ScreenText.Lines(screen));
        Assert.DoesNotContain(ScreenText.Lines(screen), x => x.Contains('/'));
    }

    private static string GameIdentitiesName(TileInhabitant inhabitant)
    {
        return ConsoleRoguelike.Application.Presentation.Identities.GameIdentities.Instance.TileInhabitantIdentityProvider.Get(inhabitant).Name;
    }

    [Fact]
    public void Turn_WithOtherPlayers_SaysWhoseTurnItIs()
    {
        Hero bo = new Hero(Guid.NewGuid(), "Bo", 100);
        TestWorldBuilder builder = new TestWorldBuilder().WithPlayer(bo, new Point(6, 5));
        World world = builder.Build();
        InhabitantInfoScreen screen = new InhabitantInfoScreen(30, 20, builder.Hero, builder.Hero, world);

        screen.UpdateView();
        Assert.Contains("Your turn", ScreenText.Lines(screen));

        world.AdvanceTurn();
        screen.UpdateView();
        Assert.Contains("Bo's turn", ScreenText.Lines(screen));
        Assert.DoesNotContain("Your turn", ScreenText.Lines(screen));
    }

    [Fact]
    public void Turn_PlayingAlone_IsNotShown()
    {
        TestWorldBuilder builder = new TestWorldBuilder();
        InhabitantInfoScreen screen = new InhabitantInfoScreen(30, 20, builder.Hero, builder.Hero, builder.Build());

        screen.UpdateView();

        Assert.DoesNotContain(ScreenText.Lines(screen), x => x.Contains("turn"));
    }

    [Fact]
    public void Player_AwayAndDead_IsMarked()
    {
        Hero bo = new Hero(Guid.NewGuid(), "Bo", 100);
        TestWorldBuilder builder = new TestWorldBuilder().WithPlayer(bo, new Point(6, 5));
        World world = builder.Build();
        InhabitantInfoScreen screen = new InhabitantInfoScreen(30, 20, bo, builder.Hero, world, x => x == bo);

        screen.UpdateView();
        Assert.Contains("Away", ScreenText.Lines(screen));
        Assert.DoesNotContain("Dead", ScreenText.Lines(screen));

        bo.Die(world, new EventBag());
        screen.UpdateView();
        Assert.Contains("Dead", ScreenText.Lines(screen));
    }

    [Fact]
    public void Player_WithoutAwayCheck_IsNeverAway()
    {
        InhabitantInfoScreen screen = new InhabitantInfoScreen(30, 20, _hero, _hero, _world);

        screen.UpdateView();

        Assert.DoesNotContain("Away", ScreenText.Lines(screen));
    }

    [Fact]
    public void Turn_OnceEveryPlayerIsDeadWhereThereAreNoNpcs_IsNotShown()
    {
        Hero bo = new Hero(Guid.NewGuid(), "Bo", 100);
        TestWorldBuilder builder = new TestWorldBuilder().WithPlayer(bo, new Point(6, 5));
        World world = builder.Build();
        InhabitantInfoScreen screen = new InhabitantInfoScreen(30, 20, builder.Hero, builder.Hero, world);
        builder.Hero.Die(world, new EventBag());
        bo.Die(world, new EventBag());

        screen.UpdateView();

        Assert.DoesNotContain(ScreenText.Lines(screen), x => x.Contains("turn"));
    }

    [Fact]
    public void UpdateView_NothingChanged_ChangesNoControl_SoThePanelIsNotDrawnAgain()
    {
        InhabitantInfoScreen screen = new InhabitantInfoScreen(30, 40, _hero, _hero, _world);
        screen.UpdateView();
        ControlHost controls = screen.ContainedScreen.GetSadComponent<ControlHost>();
        foreach (ControlBase control in controls)
        {
            control.IsDirty = false;
        }

        screen.UpdateView();

        Assert.DoesNotContain(controls, x => x.IsDirty);
    }

    [Fact]
    public void UpdateView_AResourceChanged_ChangesItsBar()
    {
        InhabitantInfoScreen screen = new InhabitantInfoScreen(30, 40, _hero, _hero, _world);
        _hero.AlterResourceCurrentValue(CharacterResource.Hp, -10, new EventBag());

        screen.UpdateView();

        Assert.Contains(ScreenText.Lines(screen), x => x.Contains("90/100"));
    }
}
