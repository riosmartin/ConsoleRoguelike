using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Main.States;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Inhabitants.Banking;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Screens.Main.States;

/// <summary>
/// The branches of <see cref="DialogState"/> for the services of the city.
/// </summary>
[Collection(SadConsoleCollection.Name)]
public class DialogStateServicesTests
{
    private readonly Innkeeper _innkeeper = new Innkeeper(Guid.NewGuid(), "Marla");
    private readonly Banker _banker = new Banker(Guid.NewGuid(), "Aldric");
    private readonly TownCrier _crier = new TownCrier(Guid.NewGuid(), "Tobias");
    private readonly World _world = new TestWorldBuilder().Build();
    private readonly RootScreen _root;
    private readonly PlayerCharacter _hero;

    public DialogStateServicesTests()
    {
        _hero = _world.Players[0];
        _hero.AlterGold(200 - _hero.Gold, new EventBag());
        _root = GameScreens.Create(_world);
    }

    private void TalkTo(Character character)
    {
        _world.CurrentMap.AddInhabitant(character, new Point(6, 5));
        if (character is Innkeeper)
            _world.CurrentMap.Premises.Add(new Premises("Inn", character.Id, new() { new(5, 5), new(6, 5) }, new(), new(), true));
        _root.MainScreen.SetState(new DialogState(_root.MainScreen, _world, _root, character));
    }

    private void MakeWanted()
    {
        _world.SetFactionHostility(CharacterFaction.Citizen, CharacterFaction.Player, new EventBag());
    }

    [Fact]
    public void Rest_TheChoiceTellsThePrice()
    {
        TalkTo(_innkeeper);

        Assert.Contains("$3", string.Join(" ", ScreenText.Lines(_root.MainScreen)));
    }

    [Fact]
    public void Rest_RecoversTheHeroForItsPrice()
    {
        TalkTo(_innkeeper);
        _hero.AlterResourceCurrentValue(CharacterResource.Hp, -40, new EventBag());

        GameScreens.Press(_root, Keys.D2);

        GameScreens.Press(_root, Keys.Enter);
        Assert.Equal((100, 176), (_hero.GetResourceCurrentValue(CharacterResource.Hp), _hero.Gold));
        Assert.Contains("You rested 8 hours for $24", GameScreens.LogText(_root));
        Assert.IsType<DefaultState>(_root.MainScreen.State);
    }

    [Fact]
    public void Rest_WithNothingToRecover_AdvancesTime()
    {
        TalkTo(_innkeeper);

        GameScreens.Press(_root, Keys.D2);

        GameScreens.Press(_root, Keys.Enter);
        Assert.Equal(176, _hero.Gold);
        Assert.Equal("16:00", _world.Clock);
    }

    [Fact]
    public void Rest_WhenWanted_IsRefused()
    {
        TalkTo(_innkeeper);
        _hero.AlterResourceCurrentValue(CharacterResource.Hp, -40, new EventBag());
        MakeWanted();

        GameScreens.Press(_root, Keys.D2);

        Assert.Equal((60, 200), (_hero.GetResourceCurrentValue(CharacterResource.Hp), _hero.Gold));
        Assert.Contains("Innkeeper Marla doesn't want to trade with you", GameScreens.LogText(_root));
    }

    [Fact]
    public void Stash_OpensTheStashOfTheVault()
    {
        BankVault vault = new BankVault(Guid.NewGuid());
        _world.CurrentMap.AddInhabitant(vault, new Point(20, 20));
        TalkTo(_banker);

        GameScreens.Press(_root, Keys.D1);

        Assert.Same(_root.DepositScreen, _root.ActiveScreen);
        Assert.Same(vault, _root.DepositScreen.Vault);
    }

    [Fact]
    public void Stash_OutsideTheTurn_OpensWithoutWaiting()
    {
        Hero other = new Hero(Guid.NewGuid(), "Bo", 100);
        World world = new TestWorldBuilder().WithPlayer(other, new Point(8, 8)).WithInhabitant(_banker, new Point(6, 5)).WithInhabitant(new BankVault(Guid.NewGuid()), new Point(20, 20)).Build();
        TestGameSession session = new TestGameSession(world);
        RootScreen root = GameScreens.Create(session);
        session.CanPlay = false;
        root.MainScreen.SetState(new DialogState(root.MainScreen, world, root, _banker));

        root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.D1));

        Assert.Same(root.DepositScreen, root.ActiveScreen);
    }

    [Fact]
    public void Crier_BecomingWanted_EndsTheTalk()
    {
        TalkTo(_crier);
        MakeWanted();

        _root.OnWorldUpdated();

        Assert.IsType<DefaultState>(_root.MainScreen.State);
        Assert.Contains("Town Crier Tobias doesn't want to talk to you", GameScreens.LogText(_root));
    }

    [Fact]
    public void Crier_ShowsAGroupAPersonAndComesBack()
    {
        TalkTo(_crier);

        GameScreens.Press(_root, Keys.D1);
        Assert.Contains("1) Tell me about Rickard, the blacksmith", ScreenText.Lines(_root.MainScreen));

        GameScreens.Press(_root, Keys.D1);
        Assert.Contains("1) Who else sells equipment or supplies?", ScreenText.Lines(_root.MainScreen));

        GameScreens.Press(_root, Keys.D1);
        Assert.Contains("1) Tell me about Rickard, the blacksmith", ScreenText.Lines(_root.MainScreen));

        GameScreens.Press(_root, Keys.D3);
        Assert.Contains("1) Who else sells equipment or supplies?", ScreenText.Lines(_root.MainScreen));
        Assert.Contains("Bob sells tools, wood, minerals, ingots and torches.", string.Join(" ", ScreenText.Lines(_root.MainScreen)));

        GameScreens.Press(_root, Keys.D1);
        Assert.Contains("3) Tell me about Bob, the general trader", ScreenText.Lines(_root.MainScreen));

        GameScreens.Press(_root, Keys.D4);
        Assert.Contains("6) Bye bye!", ScreenText.Lines(_root.MainScreen));
    }
}
