using SadConsole.UI.Controls;
using SadConsole.UI;
using ConsoleRoguelike.Application.Localization;
using ConsoleRoguelike.Application.Presentation.Identities;
using ConsoleRoguelike.Application.Presentation.Identities.Maps;
using ConsoleRoguelike.Application.Shared;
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
    public void AttackPreview_ShowsBothMeleeAttacksAndClearsWhenTheViewChanges()
    {
        InhabitantInfoScreen screen = new InhabitantInfoScreen(27, 35, _hero, _hero, _world);
        Citizen target = new Citizen(Guid.NewGuid(), "Bob");
        screen.SetInhabitant(target, attackPredictions: new[] { new AttackPrediction(60, 6, 40), new AttackPrediction(50, 5, 25) });
        List<string> lines = ScreenText.Lines(screen);
        Assert.Contains("First attack", lines);
        Assert.Contains("Hit 60% Crit 6%", lines);
        Assert.Contains("Exp. damage: 40", lines);
        Assert.Contains("Second attack", lines);
        Assert.Contains("Hit 50% Crit 5%", lines);
        Assert.Contains("Exp. damage: 25", lines);

        screen.SetInhabitant(_hero);
        Assert.DoesNotContain(ScreenText.Lines(screen), x => x.StartsWith("Exp. damage:"));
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

    [Fact]
    public void LookAt_EmptyTileClearsThePreviouslyRenderedInhabitant()
    {
        InhabitantInfoScreen screen = new InhabitantInfoScreen(27, 35, _hero, _hero, _world);
        screen.SetInhabitant(new Citizen(Guid.NewGuid(), "Bob"), Tile.StoneFloor, 0);
        ControlHost controls = screen.ContainedScreen.GetSadComponent<ControlHost>();
        ColoredLabel tile = Assert.Single(controls.OfType<ColoredLabel>(), x => x.DisplayText.String.Contains("Stone Floor"));
        tile.UpdateAndRedraw(TimeSpan.Zero);
        Assert.False(tile.IsDirty);

        screen.SetInhabitant(null, Tile.StoneFloor, 0);
        //Even the unchanged tile label must be redrawn when the old inhabitant controls disappear.
        Assert.True(tile.IsDirty);
        List<string> lines = ScreenText.Lines(screen);
        Assert.Contains("No inhabitant in sight", lines);
        Assert.DoesNotContain(lines, x => x.Contains("Bob") || x.Contains("100/100"));
    }

    [Fact]
    public void LookAt_CentersTheNamesAndFramesThemWithTheirGlyphs()
    {
        InhabitantInfoScreen screen = new InhabitantInfoScreen(27, 35, _hero, _hero, _world);
        Citizen citizen = new Citizen(Guid.NewGuid(), "Bob");
        ControlHost controls = screen.ContainedScreen.GetSadComponent<ControlHost>();
        Label faction = Assert.Single(controls.OfType<Label>(), x => x.DisplayText == "Citizen");
        screen.SetInhabitant(citizen);
        faction.UpdateAndRedraw(TimeSpan.Zero);

        screen.SetInhabitant(citizen, Tile.GrassFloor, 2);

        ColoredLabel tile = Assert.Single(controls.OfType<ColoredLabel>(), x => x.IsVisible && x.DisplayText.String.Contains("Grass Floor"));
        ColoredLabel inhabitant = Assert.Single(controls.OfType<ColoredLabel>(), x => x.IsVisible && x.DisplayText.String.Contains("Citizen Bob"));
        TileIdentity tileIdentity = GameIdentities.Instance.TileIdentityProvider.Get(Tile.GrassFloor);
        TileInhabitantIdentity inhabitantIdentity = GameIdentities.Instance.TileInhabitantIdentityProvider.Get(citizen);

        Assert.Equal($"{tileIdentity.Symbol} Grass Floor {tileIdentity.Symbol}", tile.DisplayText.String);
        Assert.Equal($"{inhabitantIdentity.Symbol} Citizen Bob {inhabitantIdentity.Symbol}", inhabitant.DisplayText.String);
        Assert.Equal(tileIdentity.Color, tile.DisplayText[0].Foreground);
        Assert.Equal(tileIdentity.Color, tile.DisplayText[tile.DisplayText.Length - 1].Foreground);
        Assert.Equal(inhabitantIdentity.Color, inhabitant.DisplayText[0].Foreground);
        Assert.All(new[] { tile, inhabitant }, x => Assert.Equal(HorizontalAlignment.Center, x.Alignment));
        Assert.Equal(HorizontalAlignment.Center, Assert.Single(controls.OfType<Label>(), x => x.DisplayText == "Dropped items: 2").Alignment);
        Assert.Equal(HorizontalAlignment.Center, faction.Alignment);
        faction.UpdateAndRedraw(TimeSpan.Zero);
        string renderedFaction = faction.Surface.GetString(0, 0, faction.Width).Replace('\0', ' ');
        Assert.Equal("Citizen", renderedFaction.Trim());
        Assert.InRange(renderedFaction.IndexOf("Citizen", StringComparison.Ordinal), 7, 8);

        screen.SetInhabitant(null, Tile.Water, 0);

        Assert.False(inhabitant.IsVisible);
        Assert.DoesNotContain(controls.OfType<Label>(), x => x.IsVisible && x.DisplayText.StartsWith("Dropped items:"));
    }

    [Fact]
    public void LookAt_ANameThatNeedsTwoRows_KeepsBothGlyphsAndTheWholeName()
    {
        string originalLanguage = GameTexts.Instance.CurrentLanguage;
        try
        {
            GameTexts.Instance.SetLanguage("es");
            InhabitantInfoScreen screen = new InhabitantInfoScreen(27, 35, _hero, _hero, _world);
            screen.SetInhabitant(null, Tile.ArmorDisplay, 0);

            TileIdentity identity = GameIdentities.Instance.TileIdentityProvider.Get(Tile.ArmorDisplay);
            ControlHost controls = screen.ContainedScreen.GetSadComponent<ControlHost>();
            List<ColoredLabel> labels = controls.OfType<ColoredLabel>().Where(x => x.IsVisible).OrderBy(x => x.Position.Y).ToList();
            Assert.Equal(2, labels.Count);
            Assert.Equal($"{identity.Symbol} {identity.Name} {identity.Symbol}", string.Join(" ", labels.Select(x => x.DisplayText.String)));
            Assert.All(labels, x => Assert.InRange(x.DisplayText.Length, 1, x.Width));
        }
        finally
        {
            GameTexts.Instance.SetLanguage(originalLanguage);
        }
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

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void UpdateView_NothingChanged_ChangesNoControl_SoThePanelIsNotDrawnAgain(bool looking)
    {
        InhabitantInfoScreen screen = new InhabitantInfoScreen(30, 40, _hero, _hero, _world);
        if (looking)
            screen.SetInhabitant(_hero, Tile.GrassFloor, 2);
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
