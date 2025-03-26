using ConsoleRoguelike.Application.Commands;
using ConsoleRoguelike.Demo.Skills.Abilities;
using ConsoleRoguelike.GameRules.Characters.Actions;
using SadConsole.Input;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Application.Screens.Main.States;

public class DefaultState : MainScreenState
{
    public DefaultState(MainScreen mainScreen, World world, RootScreen rootScreen) : base(mainScreen, world, rootScreen)
    {

    }

    public override void OnStateActivated()
    {
        _mainScreen.TargetScreen.SetTarget(_world.CurrentMap.GetInhabitantPosition(_world.Hero));
    }

    public override bool ProcessKeyboard(Keyboard keyboard)
    {
        Command command = null;

        if (_world.TurnQueue.Current.Id != _world.Hero.Id)
            return false;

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
        else if (keyboard.IsKeyPressed(Keys.H))
        {
            _world.Hero.SetNextAction(new CastSelfTargetAbilityAction(_world.Hero, new SelfHealingAbility()));
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.F))
        {
            _mainScreen.SetState(new TileTargetAbilityState(_mainScreen, _world, _rootScreen, new DealDamageTargetAbility()));
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.Q))
        {
            _rootScreen.OpenSkillsScreen();
            return true;
        }
        else if (keyboard.IsKeyPressed(Keys.Escape))
        {
            Game.Instance.MonoGameInstance.Exit();
        }

        if (command is not null)
        {
            command.Execute(_world, _rootScreen);
            return true;
        }

        return false;
    }

    public override void OnTileMouseOver(Point tilePosition)
    {
        
    }

    public override void OnFinishedPresentingEvents()
    {
        _mainScreen.TargetScreen.SetTarget(_world.CurrentMap.GetInhabitantPosition(_world.Hero));
    }

    public override void OnStateDeactivated()
    {
        
    }

    public override void OnTileClicked(Point tilePosition)
    {
        
    }
}