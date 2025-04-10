using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class WalkAction : CharacterAction
{
    private const int BaseSpCost = 50;
    public Point Direction { get; private set; }

    public WalkAction(Point direction)
    {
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

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int> { { CharacterResource.Sp, BaseSpCost } };
    }
}