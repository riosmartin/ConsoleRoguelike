using ConsoleRoguelike.Application.Commands;
using ConsoleRoguelike.Demo.Skills.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions;
using SadConsole.Input;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Application.Screens.Main.States;

public abstract class MainScreenState
{
    protected readonly MainScreen _mainScreen;
    protected readonly World _world;
    protected readonly RootScreen _rootScreen;

    protected MainScreenState(MainScreen mainScreen, World world, RootScreen rootScreen)
    {
        _mainScreen = mainScreen ?? throw new ArgumentNullException(nameof(mainScreen));
        _world = world ?? throw new ArgumentNullException(nameof(world));
        _rootScreen = rootScreen ?? throw new ArgumentNullException(nameof(rootScreen));
    }

    public abstract void OnStateActivated();
    public abstract void OnStateDeactivated();
    public abstract bool ProcessKeyboard(Keyboard keyboard);
    public abstract void OnTileMouseOver(Point tilePosition);
    public abstract void OnFinishedPresentingEvents();
    public abstract void OnTileClicked(Point tilePosition);
}