using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class WalkAction : CharacterAction
{
    public Dictionary<CharacterResource, int> ActionCosts { get; }
    public Point Direction { get; private set; }

    public WalkAction(Point direction)
    {
        ActionCosts = new Dictionary<CharacterResource, int>() { { CharacterResource.Sp, 2 } };
        //TODO Validate direction?
        Direction = direction;
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Point newPosition = world.CurrentMap.GetInhabitantPosition(performer) + Direction;
        eventBag.AddEvent(new CharacterWalkedEvent(performer, world.CurrentMap.GetInhabitantPosition(performer), newPosition));
        world.CurrentMap.MoveInhabitant(performer, newPosition);
    }

    public ActionResult Validate(Character performer, World world)
    {
        Point characterPosition = world.CurrentMap.GetInhabitantPosition(performer);
        Point destination = characterPosition + Direction;

        if (Math.Abs(Direction.X) > 1 || Math.Abs(Direction.Y) > 1)
            return new OutOfRangeResult();

        if (world.CurrentMap.IsOutOfBounds(destination))
            return new InvalidMovementResult(destination);

        if (!world.CurrentMap.Tiles[destination.X, destination.Y].IsWalkable())
            return new InvalidMovementResult(destination);

        if (world.CurrentMap.Inhabitants.Values.Any(x => x.Position == destination))
            return new InvalidMovementResult(destination);

        return new SuccessfulActionResult();
    }
}