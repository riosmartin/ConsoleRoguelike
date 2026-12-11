using ConsoleRoguelike.Application.Screens.Main;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Inhabitants.Signposts;

namespace ConsoleRoguelike.Application.Tests.Screens.Main;

[Collection(SadConsoleCollection.Name)]
public class InhabitantInfoScreenTests
{
    private readonly Hero _hero = new Hero(Guid.NewGuid(), "Potamia", 100, 50);

    public InhabitantInfoScreenTests()
    {
        HeadlessGameHost.Start();
    }

    [Fact]
    public void Constructor_NullInhabitant_Throws()
    {
        Assert.Throws<ArgumentException>(() => new InhabitantInfoScreen(30, 20, null));
    }

    [Fact]
    public void Character_ShowsItsNameAndEveryResourceItHas()
    {
        InhabitantInfoScreen screen = new InhabitantInfoScreen(30, 20, _hero);
        _hero.AlterResourceCurrentValue(CharacterResource.Hp, -10, new EventBag());

        screen.SetInhabitant(_hero);

        List<string> lines = ScreenText.Lines(screen);
        Assert.Contains(lines, x => x.EndsWith("Potamia"));
        Assert.Contains("90/100", lines);
        Assert.Contains("50/50", lines);
        Assert.Contains("100/100", lines);
        Assert.Equal(3, lines.Count(x => x.Contains('/')));
    }

    [Fact]
    public void Character_WithMana_ShowsItsManaBar()
    {
        InhabitantInfoScreen screen = new InhabitantInfoScreen(30, 30, _hero);
        _hero.AlterResourceMaxValue(CharacterResource.RedMana, 4, new EventBag());

        screen.SetInhabitant(_hero);

        Assert.Contains("0/4", ScreenText.Lines(screen));
    }

    [Fact]
    public void CharacterWithoutName_ShowsOnlyItsKind()
    {
        Citizen citizen = new Citizen(Guid.NewGuid(), string.Empty);
        InhabitantInfoScreen screen = new InhabitantInfoScreen(30, 20, _hero);

        screen.SetInhabitant(citizen);

        Assert.DoesNotContain(ScreenText.Lines(screen), x => x.EndsWith(" "));
        Assert.Equal(GameIdentitiesName(citizen), ScreenText.Lines(screen)[1]);
    }

    [Fact]
    public void NonCharacterInhabitant_ShowsOnlyItsName()
    {
        Signpost signpost = new Signpost(Guid.NewGuid(), SignpostMessage.RickardsArmory);
        InhabitantInfoScreen screen = new InhabitantInfoScreen(30, 20, _hero);

        screen.SetInhabitant(signpost);

        List<string> lines = ScreenText.Lines(screen);
        Assert.Contains(GameIdentitiesName(signpost), lines);
        Assert.DoesNotContain(lines, x => x.Contains('/'));
    }

    [Fact]
    public void NoInhabitant_ShowsThatNothingIsSelected()
    {
        InhabitantInfoScreen screen = new InhabitantInfoScreen(30, 20, _hero);

        screen.SetInhabitant(null);

        Assert.Contains("No target selected", ScreenText.Lines(screen));
        Assert.DoesNotContain(ScreenText.Lines(screen), x => x.Contains('/'));
    }

    private static string GameIdentitiesName(TileInhabitant inhabitant)
    {
        return ConsoleRoguelike.Application.Presentation.Identities.GameIdentities.Instance.TileInhabitantIdentityProvider.Get(inhabitant).Name;
    }
}
