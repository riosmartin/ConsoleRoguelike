using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Main.States;
using ConsoleRoguelike.Application.Sessions;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.Shared.Logging;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Screens.Main;

[Collection(SadConsoleCollection.Name)]
public class MainScreenTests
{
    private readonly TestWorldBuilder _builder = new TestWorldBuilder();

    [Fact]
    public void Update_NothingToPresent_RunsTheEngineUntilTheHeroMustAct()
    {
        World world = _builder.Build();
        RootScreen root = new RootScreen(new LocalGameSession(world, new NullLogger()));

        root.MainScreen.Update(TimeSpan.FromMilliseconds(16));

        Assert.Equal(TurnState.PlayingTurn, world.Players[0].TurnState);
        Assert.Same(world.Players[0], world.CurrentCharacter());
        //Starting a turn has nothing to present.
        Assert.False(root.EventPresentationEngine.IsPresenting);
    }

    [Fact]
    public void ProcessKeyboard_WhilePresentingEvents_IsIgnored()
    {
        World world = _builder.Build();
        RootScreen root = new RootScreen(new LocalGameSession(world, new NullLogger()));
        root.MainScreen.Update(TimeSpan.FromMilliseconds(16));
        root.MainScreen.ProcessKeyboard(KeyboardInput.Press(Keys.D));
        root.MainScreen.Update(TimeSpan.FromMilliseconds(16));
        Assert.True(root.EventPresentationEngine.IsPresenting);

        bool handled = root.MainScreen.ProcessKeyboard(KeyboardInput.Press(Keys.D));

        Assert.True(handled);
        Assert.Null(world.Players[0].GetAction(world));
    }

    [Fact]
    public void ProcessKeyboard_NoKeysDown_IsIgnored()
    {
        World world = _builder.Build();
        RootScreen root = GameScreens.Create(world);

        bool handled = root.MainScreen.ProcessKeyboard(KeyboardInput.Press());

        Assert.True(handled);
        Assert.Null(world.Players[0].GetAction(world));
    }

    [Fact]
    public void ProcessKeyboard_ReleasingShiftWhilePresentingEvents_EndsLooking()
    {
        RootScreen root = GameScreens.Create(_builder.Build());
        root.ProcessKeyboard(KeyboardInput.Press(Keys.D));
        root.ProcessKeyboard(KeyboardInput.Press(Keys.LeftShift));
        Assert.IsType<LookAtState>(root.MainScreen.State);
        root.MainScreen.Update(TimeSpan.FromMilliseconds(16));
        Assert.True(root.IsInputBlocked);

        root.ProcessKeyboard(KeyboardInput.Press());

        Assert.IsType<DefaultState>(root.MainScreen.State);
    }

    [Fact]
    public void Update_AfterPresentingAWalk_MovesTheHeroOnTheMap()
    {
        World world = _builder.Build();
        RootScreen root = GameScreens.Create(world);

        GameScreens.Press(root, Keys.S);

        Assert.Equal(new Point(5, 6), world.CurrentMap.GetInhabitantPosition(world.Players[0]));
        Assert.Equal(new Point(5, 6), root.MainScreen.MapScreen.GetInhabitantPosition(world.Players[0]));
    }

    [Fact]
    public void SetState_DeactivatesThePreviousStateAndActivatesTheNewOne()
    {
        RootScreen root = GameScreens.Create(_builder.Build());
        int childrenBefore = root.MainScreen.MapScreen.ContainedScreen.Children.Count;

        root.MainScreen.SetState(new LookAtState(root.MainScreen, root.World, root));

        Assert.IsType<LookAtState>(root.MainScreen.State);
        Assert.Equal(childrenBefore + 1, root.MainScreen.MapScreen.ContainedScreen.Children.Count);
    }

    [Fact]
    public void PresentInvalidActionResult_LogsWhyItCantBeDone()
    {
        RootScreen root = GameScreens.Create(_builder.Build());

        root.MainScreen.PresentInvalidActionResult(new PassAction(), new OutOfRangeResult());

        Assert.Contains("That is too far away", GameScreens.LogText(root));
    }

    [Fact]
    public void Constructor_ShowsTheHeroInTheCharacterPanel()
    {
        RootScreen root = GameScreens.Create(_builder.Build());

        Assert.Contains("Hero Hero", ScreenText.Lines(root.MainScreen.InhabitantInfoScreen));
        Assert.Same(root.World, root.MainScreen.World);
        Assert.Same(root, root.MainScreen.RootScreen);
    }
}
