using ConsoleRoguelike.Application.Commands;
using SadConsole.Input;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Application.Screens.Main.States;

public class DefaultState : MainScreenState
{
    public DefaultState(MainScreen mainScreen, World world, RootScreen rootScreen) : base(mainScreen, world, rootScreen)
    {

    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        //Every key works outside the hero's turn too: the session refuses the actions sent then.
        Command command = null;

        if (keyboard.IsKeyPressed(Keys.W))
        {
            command = new WalkCommand(new Point(0, -1));
        }
        else if (keyboard.IsKeyPressed(Keys.S))
        {
            command = new WalkCommand(new Point(0, 1));
        }
        else if (keyboard.IsKeyPressed(Keys.A))
        {
            command = new WalkCommand(new Point(-1, 0));
        }
        else if (keyboard.IsKeyPressed(Keys.D))
        {
            command = new WalkCommand(new Point(1, 0));
        }
        else if (keyboard.IsKeyPressed(Keys.Space))
        {
            command = new PassCommand();
        }
        else if (keyboard.IsKeyPressed(Keys.I))
        {
            _rootScreen.OpenInventory();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.G))
        {
            command = new PickUpItemsCommand();
        }
        else if (keyboard.IsKeyPressed(Keys.Q))
        {
            _rootScreen.OpenSkillsScreen();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.L))
        {
            _mainScreen.SetState(new LookAtState(_mainScreen, _world, _rootScreen));
        }
        else if (keyboard.IsKeyPressed(Keys.T))
        {
            _mainScreen.SetState(new StealingState(_mainScreen, _world, _rootScreen));
        }
        else if (keyboard.IsKeyPressed(Keys.F))
        {
            _mainScreen.SetState(new AttackState(_mainScreen, _world, _rootScreen));
        }
        else if (keyboard.IsKeyPressed(Keys.OemPlus))
        {
            _mainScreen.MapScreen.ZoomIn();
        }
        else if (keyboard.IsKeyPressed(Keys.OemMinus))
        {
            _mainScreen.MapScreen.ZoomOut();
        }
        else if (keyboard.IsKeyPressed(Keys.Escape))
        {
            _rootScreen.OpenPauseMenu();
            return true;
        }

        if (command is not null)
        {
            //A dead hero isn't on the map (its headstone is), and can only wait to be resurrected.
            if (_world.CurrentMap.InhabitantExists(_rootScreen.Session.Hero))
                command.Execute(_world, _rootScreen);
            return true;
        }

        return false;
    }

    public override void OnStateActivated()
    {
        _mainScreen.InhabitantInfoScreen.SetInhabitant(_rootScreen.Session.Hero);
    }

    public override void OnTileMouseOver(Point tilePosition)
    {
        
    }

    public override void OnFinishedPresentingEvents()
    {
        
    }

    public override void OnStateDeactivated()
    {
        
    }

    public override void OnTileClicked(Point tilePosition)
    {
        
    }
}