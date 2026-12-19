using ConsoleRoguelike.Demo.Inhabitants.Camping;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Characters.Actions;

public class PackTentAction : CharacterAction
{
    public DeployedTent Tent { get; }
    public PackTentAction(DeployedTent tent) => Tent = tent;
    public ActionResult Validate(Character performer, World world)
    {
        if (performer is not PlayerCharacter || !world.CurrentMap.InhabitantExists(Tent)) return new InvalidTargetResult();
        Point center = world.CurrentMap.GetInhabitantPosition(Tent);
        if (!PointExtensions.NeighborDirections.Contains(center - world.CurrentMap.GetInhabitantPosition(performer)) ||
            world.CurrentMap.Inhabitants.Values.Any(x => x.Object is Character character && character != performer && PointExtensions.NeighborDirections.Contains(center - x.Position)))
            return new InvalidTargetResult();
        return new SuccessfulActionResult();
    }
    public void Perform(Character performer, World world, EventBag eventBag)
    {
        world.CurrentMap.RemoveInhabitant(Tent);
        ((Humanoid)performer).AddItem(Tent.Tent);
    }
    public bool ConsumesTurn => true;
    public Dictionary<CharacterResource, int> GetActionCosts(Character performer) => new();
}