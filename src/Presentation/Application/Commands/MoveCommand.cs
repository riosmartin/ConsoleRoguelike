using ConsoleRoguelike.GameRules;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.Application.Commands;

public class MoveCommand : Command
{
    private Point _delta;

    public MoveCommand(Point delta)
    {
        _delta = delta;
    }

    public CharacterAction GetAction(Character performer, GameState gameState)
    {
        Point targetPosition = gameState.CurrentMap.GetInhabitantPosition(performer) + _delta;
        if (gameState.CurrentMap.IsOutOfBounds(targetPosition))
            return new MoveAction(_delta);

        if (gameState.CurrentMap.GetInhabitantAt(targetPosition) is not null)
            return new MeleeAttackAction(targetPosition);

        return new MoveAction(_delta);
    }

}