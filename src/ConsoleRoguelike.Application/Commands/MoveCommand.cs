using ConsoleRoguelike.Application.Screens;
using ConsoleRoguelike.Application.Screens.Main;
using ConsoleRoguelike.GameRules;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;

namespace ConsoleRoguelike.Application.Commands;

public class MoveCommand : Command
{
    private Point _delta;

    public MoveCommand(Point delta)
    {
        _delta = delta;
    }

    public void Execute(GameState gameState, RootScreen rootScreen)
    {
        Point targetPosition = gameState.CurrentMap.GetInhabitantPosition(gameState.Hero) + _delta;

        if (gameState.CurrentMap.GetInhabitantAt(targetPosition) is not null)
        {
            gameState.Hero.SetNextAction(new MeleeAttackAction(targetPosition));
            return;
        }

        gameState.Hero.SetNextAction(new WalkAction(_delta));
    }
}