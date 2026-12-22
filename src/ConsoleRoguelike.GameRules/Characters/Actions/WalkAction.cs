using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Maps;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class WalkAction : CharacterAction
{
    public Point Direction { get; }

    public WalkAction(Point direction)
    {
        //TODO Validate direction?
        Direction = direction;
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Point newPosition = world.CurrentMap.GetInhabitantPosition(performer) + Direction;
        if (world.CurrentMap.IsOutOfBounds(newPosition))
        {
            ChangeMap(performer, GetBorderTransition(performer, world), world, eventBag);
            if (performer is PlayerCharacter traveler)
                traveler.TrainWalking(world, eventBag);
            return;
        }

        eventBag.AddEvent(new CharacterWalkedEvent(performer, world.CurrentMap.GetInhabitantPosition(performer), newPosition));
        world.CurrentMap.MoveInhabitant(performer, newPosition);
        if (performer is PlayerCharacter walkingPlayer && Direction != Point.None && Direction != new Point(0, 0))
            walkingPlayer.TrainWalking(world, eventBag);

        MapTransition transition = world.CurrentMap.GetTransitionAt(newPosition);
        if (transition is null || performer is not PlayerCharacter)
            return;

        if (transition.DestinationMap == world.CurrentMap)
            Teleport(performer, transition, world, eventBag);
        else
            ChangeMap(performer, transition, world, eventBag);
    }

    //Only the player can leave the map.
    private MapTransition GetBorderTransition(Character performer, World world)
    {
        if (performer is not PlayerCharacter)
            return null;

        Point position = world.CurrentMap.GetInhabitantPosition(performer);
        return world.CurrentMap.BorderingMaps.Keys.Where(x => x.GetDirection() == Direction)
                                                  .Select(x => world.CurrentMap.GetBorderTransition(position, x))
                                                  .SingleOrDefault();
    }

    private void Teleport(Character performer, MapTransition transition, World world, EventBag eventBag)
    {
        Point previousPosition = world.CurrentMap.GetInhabitantPosition(performer);
        Point arrivalPosition = world.CurrentMap.GetNearestFreePosition(transition.DestinationPosition);
        if (arrivalPosition == Point.None)
            return;

        world.CurrentMap.MoveInhabitant(performer, arrivalPosition);
        eventBag.AddEvent(new CharacterTeleportedEvent(performer, previousPosition, arrivalPosition));
    }

    private void ChangeMap(Character performer, MapTransition transition, World world, EventBag eventBag)
    {
        TileMap previousMap = world.CurrentMap;
        Point arrivalPosition = world.ChangeMap(transition.DestinationMap, transition.DestinationPosition, (PlayerCharacter)performer);
        eventBag.AddEvent(new CharacterChangedMapEvent(performer, previousMap, transition.DestinationMap, arrivalPosition));
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (performer.GetBuff<Buffs.StaggerBuff>() is { Deferred: false } || performer.GetBuff<Buffs.HamstringBuff>() is { Deferred: false })
            return new InvalidMovementResult(world.CurrentMap.GetInhabitantPosition(performer) + Direction);
        Point characterPosition = world.CurrentMap.GetInhabitantPosition(performer);
        Point destination = characterPosition + Direction;

        if (Math.Abs(Direction.X) > 1 || Math.Abs(Direction.Y) > 1)
            return new OutOfRangeResult();

        if (world.CurrentMap.IsOutOfBounds(destination))
            return GetBorderTransition(performer, world) is null ? new InvalidMovementResult(destination) : new SuccessfulActionResult();

        if (!world.CurrentMap.Tiles[destination.X, destination.Y].IsWalkable())
            return new InvalidMovementResult(destination);

        if (world.CurrentMap.Inhabitants.Values.Any(x => x.Position == destination))
            return new InvalidMovementResult(destination);

        return new SuccessfulActionResult();
    }

    public bool ConsumesTurn => true;

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int>();
    }
}