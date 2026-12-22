using ConsoleRoguelike.Application.Commands;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Bodies;
using ConsoleRoguelike.GameRules.Combat;
using SadConsole.Input;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Application.Screens.Main.States;

public class DefaultState : MainScreenState
{
    //The menu and the zoom are for the dead too.
    private static readonly Keys[] _livingHeroKeys = { GameplayKeyBindings.North.Key, GameplayKeyBindings.South.Key, GameplayKeyBindings.West.Key, GameplayKeyBindings.East.Key, GameplayKeyBindings.Pass.Key, GameplayKeyBindings.Inventory.Key, GameplayKeyBindings.Pickup.Key, GameplayKeyBindings.Skills.Key, GameplayKeyBindings.Steal.Key, GameplayKeyBindings.Attack.Key, GameplayKeyBindings.Craft.Key, GameplayKeyBindings.Gather.Key };

    public DefaultState(MainScreen mainScreen, World world, RootScreen rootScreen) : base(mainScreen, world, rootScreen)
    {

    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        //A dead hero isn't on the map (its headstone is), and can only wait to be resurrected.
        if (!_world.CurrentMap.InhabitantExists(_rootScreen.Session.Hero) && _livingHeroKeys.Any(keyboard.IsKeyPressed))
            return true;

        //Every key works outside the hero's turn too: the session refuses the actions sent then.
        Command command = null;

        if (keyboard.IsKeyPressed(GameplayKeyBindings.North.Key))
        {
            command = new WalkCommand(new Point(0, -1));
        }
        else if (keyboard.IsKeyPressed(GameplayKeyBindings.South.Key))
        {
            command = new WalkCommand(new Point(0, 1));
        }
        else if (keyboard.IsKeyPressed(GameplayKeyBindings.West.Key))
        {
            command = new WalkCommand(new Point(-1, 0));
        }
        else if (keyboard.IsKeyPressed(GameplayKeyBindings.East.Key))
        {
            command = new WalkCommand(new Point(1, 0));
        }
        else if (keyboard.IsKeyPressed(GameplayKeyBindings.Pass.Key))
        {
            command = new PassCommand();
        }
        else if (keyboard.IsKeyPressed(GameplayKeyBindings.Inventory.Key))
        {
            _rootScreen.OpenInventory();
            return true;
        }
        else if (keyboard.IsKeyPressed(GameplayKeyBindings.Pickup.Key))
        {
            command = new PickUpItemsCommand();
        }
        else if (keyboard.IsKeyPressed(GameplayKeyBindings.Skills.Key))
        {
            _rootScreen.OpenSkillsScreen();
            return true;
        }
        else if (keyboard.IsKeyPressed(GameplayKeyBindings.Craft.Key))
        {
            _rootScreen.OpenCraftingScreen();
            return true;
        }
        else if (keyboard.IsKeyPressed(GameplayKeyBindings.Steal.Key))
        {
            _mainScreen.SetState(new StealingState(_mainScreen, _world, _rootScreen));
        }
        else if (keyboard.IsKeyPressed(GameplayKeyBindings.Attack.Key))
        {
            if (_rootScreen.Session.Hero.GetEquipment(BodyPart.MainHand) is ReloadableWeapon { IsLoaded: false })
                _rootScreen.Session.SubmitAction(new ReloadAction());
            else
                _mainScreen.SetState(new AttackState(_mainScreen, _world, _rootScreen));
            return true;
        }
        else if (keyboard.IsKeyPressed(GameplayKeyBindings.Gather.Key))
        {
            _mainScreen.SetState(new GatherState(_mainScreen, _world, _rootScreen));
            return true;
        }
        else if (keyboard.IsKeyPressed(GameplayKeyBindings.ZoomIn.Key))
        {
            _mainScreen.MapScreen.ZoomIn();
        }
        else if (keyboard.IsKeyPressed(GameplayKeyBindings.ZoomOut.Key))
        {
            _mainScreen.MapScreen.ZoomOut();
        }
        else if (keyboard.IsKeyPressed(GameplayKeyBindings.Pause.Key))
        {
            _rootScreen.OpenPauseMenu();
            return true;
        }

        if (command is not null)
        {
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
