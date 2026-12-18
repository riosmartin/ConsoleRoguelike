using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Main.States;
using ConsoleRoguelike.Application.Tests.Fixtures.Headless;
using ConsoleRoguelike.Demo.Characters;
using ConsoleRoguelike.Demo.Items.Instances.Food;
using ConsoleRoguelike.GameRules.Characters.Actions;
using SadConsole.Input;

namespace ConsoleRoguelike.Application.Tests.Screens.Main.States;

[Collection(SadConsoleCollection.Name)]
public class DefaultStateTests
{
    private readonly TestWorldBuilder _builder = new TestWorldBuilder();

    [Theory]
    [InlineData(Keys.W, 0, -1)]
    [InlineData(Keys.S, 0, 1)]
    [InlineData(Keys.A, -1, 0)]
    [InlineData(Keys.D, 1, 0)]
    public void MovementKeys_QueueAWalkInTheirDirection(Keys key, int dx, int dy)
    {
        World world = _builder.Build();
        RootScreen root = GameScreens.Create(world);

        bool handled = root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(key));

        Assert.True(handled);
        Assert.Equal(new Point(dx, dy), Assert.IsType<WalkAction>(world.Players[0].GetAction(world)).Direction);
    }

    [Fact]
    public void Space_QueuesAPass()
    {
        World world = _builder.Build();
        RootScreen root = GameScreens.Create(world);

        root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.Space));

        Assert.IsType<PassAction>(world.Players[0].GetAction(world));
    }

    [Fact]
    public void G_OnASingleItem_QueuesLootingIt()
    {
        World world = _builder.Build();
        world.CurrentMap.AddItem(DemoItemFactory.Create(typeof(Apple)), new Point(5, 5), new EventBag());
        RootScreen root = GameScreens.Create(world);

        root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.G));

        Assert.IsType<LootItemsFromTileAction>(world.Players[0].GetAction(world));
    }

    [Fact]
    public void I_OpensTheInventory()
    {
        RootScreen root = GameScreens.Create(_builder.Build());

        Assert.True(root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.I)));

        Assert.Same(root.InventoryScreen, root.ActiveScreen);
    }

    [Fact]
    public void Q_OpensTheSkills()
    {
        RootScreen root = GameScreens.Create(_builder.Build());

        Assert.True(root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.Q)));

        Assert.Same(root.SkillsScreen, root.ActiveScreen);
    }

    [Fact]
    public void L_DoesNothingOnTheMap()
    {
        RootScreen root = GameScreens.Create(_builder.Build());

        GameScreens.Press(root, Keys.L);

        Assert.IsType<DefaultState>(root.MainScreen.State);
    }

    [Fact]
    public void T_SwitchesToStealing()
    {
        RootScreen root = GameScreens.Create(_builder.Build());

        root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.T));

        Assert.IsType<StealingState>(root.MainScreen.State);
    }

    [Fact]
    public void F_SwitchesToAttacking()
    {
        RootScreen root = GameScreens.Create(_builder.Build());

        root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.F));

        Assert.IsType<AttackState>(root.MainScreen.State);
    }

    [Fact]
    public void PlusAndMinus_ZoomTheMap()
    {
        RootScreen root = GameScreens.Create(_builder.Build());

        root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.OemPlus));
        Assert.Equal(4, root.MainScreen.MapScreen.CameraZoom);

        root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.OemMinus));
        root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.OemMinus));
        Assert.Equal(1, root.MainScreen.MapScreen.CameraZoom);
    }

    [Fact]
    public void UnboundKey_IsNotHandled()
    {
        World world = _builder.Build();
        RootScreen root = GameScreens.Create(world);

        Assert.False(root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.Z)));
        Assert.Null(world.Players[0].GetAction(world));
    }

    [Fact]
    public void ActionKeys_WhenItIsNotTheHeroTurn_AreRefused()
    {
        Citizen citizen = new Citizen(Guid.NewGuid(), "Bob");
        World world = _builder.WithInhabitant(citizen, new Point(10, 10)).Build();
        RootScreen root = GameScreens.Create(world);
        world.AdvanceTurn();

        Assert.True(root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.D)));

        Assert.Null(world.Players[0].GetAction(world));
        Assert.Contains("It's not your turn", GameScreens.LogText(root));
    }

    [Fact]
    public void OtherKeys_WhenItIsNotTheHeroTurn_StillWork()
    {
        Citizen citizen = new Citizen(Guid.NewGuid(), "Bob");
        World world = _builder.WithInhabitant(citizen, new Point(10, 10)).Build();
        RootScreen root = GameScreens.Create(world);
        world.AdvanceTurn();

        Assert.True(root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.I)));

        Assert.Same(root.InventoryScreen, root.ActiveScreen);
    }

    [Fact]
    public void Escape_OpensThePauseMenuOverTheMap()
    {
        RootScreen root = GameScreens.Create(_builder.Build());

        Assert.True(root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.Escape)));

        Assert.Same(root.PauseMenuScreen, root.ActiveScreen);
        Assert.True(root.PauseMenuScreen.IsVisible);
        Assert.True(root.MainScreen.IsVisible);
    }

    [Fact]
    public void Keys_WhileTheHeroIsDead_DoNothing()
    {
        Citizen citizen = new Citizen(Guid.NewGuid(), "Bob");
        World world = _builder.WithInhabitant(citizen, new Point(10, 10)).Build();
        RootScreen root = GameScreens.Create(world);
        world.CurrentMap.RemoveInhabitant(root.Session.Hero);

        Assert.True(root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.D)));

        Assert.Null(world.Players[0].GetAction(world));
        Assert.DoesNotContain("It's not your turn", GameScreens.LogText(root));
    }

    [Fact]
    public void Activation_ShowsTheHeroInTheCharacterPanel()
    {
        Citizen citizen = new Citizen(Guid.NewGuid(), "Bob");
        RootScreen root = GameScreens.Create(_builder.WithInhabitant(citizen, new Point(10, 10)).Build());
        root.MainScreen.InhabitantInfoScreen.SetInhabitant(citizen);

        root.MainScreen.SetState(new DefaultState(root.MainScreen, root.World, root));

        Assert.Contains("Hero Hero", ScreenText.Lines(root.MainScreen.InhabitantInfoScreen));
    }

    [Fact]
    public void MouseAndPresentationCallbacks_DoNothing()
    {
        World world = _builder.Build();
        RootScreen root = GameScreens.Create(world);
        MainScreenState state = root.MainScreen.State;

        state.OnTileMouseOver(new Point(1, 1));
        state.OnTileClicked(new Point(1, 1));
        state.OnFinishedPresentingEvents();

        Assert.Same(state, root.MainScreen.State);
        Assert.Null(world.Players[0].GetAction(world));
    }

    private RootScreen CreateWithTheHeroDead()
    {
        World world = _builder.WithPlayer(new Hero(Guid.NewGuid(), "Bo", 100), new Point(6, 5)).Build();
        RootScreen root = GameScreens.Create(new TestGameSession(world));
        EventBag eventBag = new EventBag();
        root.Session.Hero.Die(world, eventBag);
        GameScreens.Present(root, eventBag);
        return root;
    }

    [Theory]
    [InlineData(Keys.I)]
    [InlineData(Keys.Q)]
    [InlineData(Keys.T)]
    [InlineData(Keys.F)]
    public void ScreenAndTargetingKeys_WhileTheHeroIsDeadAndAnAllyLives_DoNothing(Keys key)
    {
        RootScreen root = CreateWithTheHeroDead();

        Assert.True(root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(key)));

        Assert.Same(root.MainScreen, root.ActiveScreen);
        Assert.IsType<DefaultState>(root.MainScreen.State);
    }

    [Fact]
    public void Shift_WhileTheHeroIsDeadAndAnAllyLives_DoesNothing()
    {
        RootScreen root = CreateWithTheHeroDead();

        GameScreens.Press(root, Keys.LeftShift);

        Assert.IsType<DefaultState>(root.MainScreen.State);
    }

    [Fact]
    public void EscapeAndZoom_WhileTheHeroIsDead_StillWork()
    {
        RootScreen root = CreateWithTheHeroDead();

        root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.OemPlus));
        root.MainScreen.State.ProcessKeyboard(KeyboardInput.Press(Keys.Escape));

        Assert.Equal(4, root.MainScreen.MapScreen.CameraZoom);
        Assert.Same(root.PauseMenuScreen, root.ActiveScreen);
    }
}
