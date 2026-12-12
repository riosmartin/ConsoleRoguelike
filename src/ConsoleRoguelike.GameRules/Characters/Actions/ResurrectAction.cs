using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

/// <summary>
/// A living player brings a dead one back, standing next to their headstone. The dead player comes back at once, on the headstone's
/// tile, with 1 HP. The ritual's cost leaves the performer's SP deep in negative, so it passes its next turns: 5 turns spent in total
/// for a performer with 100 max SP.
/// </summary>
public class ResurrectAction : CharacterAction
{
    public const int SpCost = 500;
    public Headstone Headstone { get; }

    public ResurrectAction(Headstone headstone)
    {
        Headstone = headstone;
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        Point position = world.CurrentMap.GetInhabitantPosition(Headstone);
        world.CurrentMap.RemoveInhabitant(Headstone);

        PlayerCharacter resurrected = Headstone.Player;
        resurrected.Resurrect(eventBag);
        world.CurrentMap.AddInhabitant(resurrected, position);
        world.AddCharacterAfter(resurrected, performer);

        eventBag.AddEvent(new PlayerCharacterResurrectedEvent(performer, resurrected, Headstone, position));
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (performer is not PlayerCharacter)
            return new InvalidPerformerResult(performer);

        if (Headstone is null || !world.CurrentMap.InhabitantExists(Headstone))
            return new InvalidTargetResult();

        if (!world.CurrentMap.GetInhabitantPosition(performer).IsAdjacent(world.CurrentMap.GetInhabitantPosition(Headstone)))
            return new OutOfRangeResult();

        return new SuccessfulActionResult();
    }

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int> { { CharacterResource.Sp, SpCost } };
    }
}
