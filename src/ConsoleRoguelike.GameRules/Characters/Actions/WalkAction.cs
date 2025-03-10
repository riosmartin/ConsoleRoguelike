using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class WalkAction : CharacterAction
{
    public int SpCost => 2;
    public Point Direction { get; private set; }

    public WalkAction(Point direction)
    {
        //TODO Validate direction?
        Direction = direction;
    }

    public void Perform(Character performer, GameState gameState, EventBag eventBag)
    {
        Point newPosition = gameState.CurrentMap.GetInhabitantPosition(performer) + Direction;
        eventBag.AddEvent(new CharacterWalkedEvent(performer, gameState.CurrentMap.GetInhabitantPosition(performer), newPosition));
        gameState.CurrentMap.MoveInhabitant(performer, newPosition);
    }

    public ActionResult Validate(Character performer, GameState gameState)
    {
        Point characterPosition = gameState.CurrentMap.GetInhabitantPosition(performer);
        Point destination = characterPosition + Direction;

        if (Math.Abs(Direction.X) > 1 || Math.Abs(Direction.Y) > 1)
            return new OutOfRangeResult();

        if (gameState.CurrentMap.IsOutOfBounds(destination))
            return new InvalidMovementResult(destination);

        if (!gameState.CurrentMap.Tiles[destination.X, destination.Y].IsWalkable())
            return new InvalidMovementResult(destination);

        if (gameState.CurrentMap.Inhabitants.Values.Any(x => x.Position == destination))
            return new InvalidMovementResult(destination);

        return new SuccessfulActionResult();
    }
}