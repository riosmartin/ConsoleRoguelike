using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class MoveAction : CharacterAction
{
    public int SpCost => 2;
    public Point Direction { get; private set; }

    public MoveAction(Point direction)
    {
        //TODO Validate direction?
        Direction = direction;
    }

    public void Perform(Character performer, GameState gameState, EventBag eventBag)
    {
        
        gameState.CurrentMap.MoveInhabitant(performer, Direction);
    }

    public ActionResult Validate(Character performer, GameState gameState)
    {
        Point characterPosition = gameState.CurrentMap.Inhabitants.Single(x => x.Object.Id == performer.Id).Position;
        Point destination = characterPosition + Direction;

        if (Math.Abs(Direction.X) > 1 || Math.Abs(Direction.Y) > 1)
            return new OutOfRangeResult();

        
        if (gameState.CurrentMap.IsOutOfBounds(destination))
            return new InvalidMovementResult(destination);

        if (!gameState.CurrentMap.Tiles[destination.X, destination.Y].IsWalkable())
            return new InvalidMovementResult(destination);

        if (gameState.CurrentMap.Inhabitants.Any(x => x.Position == destination))
            return new InvalidMovementResult(destination);

        return new SuccessfulActionResult();
    }
}