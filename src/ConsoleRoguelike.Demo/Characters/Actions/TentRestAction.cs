using ConsoleRoguelike.Demo.Characters.Actions.Results;
using ConsoleRoguelike.Demo.Inhabitants.Camping;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;
using ConsoleRoguelike.Shared;

namespace ConsoleRoguelike.Demo.Characters.Actions;

public class TentRestAction : TimeAdvancingAction
{
    public DeployedTent Tent { get; }
    public int Hours { get; }
    public TentRestAction(DeployedTent tent, int hours)
    {
        Tent = tent;
        Hours = hours;
    }
    public ActionResult Validate(Character performer, World world)
    {
        if (performer is not PlayerCharacter || !world.CurrentMap.InhabitantExists(Tent)) return new InvalidTargetResult();
        if (Hours < RestAction.MinimumHours || Hours > RestAction.MaximumHours) return new InvalidRestDurationResult();
        Point center = world.CurrentMap.GetInhabitantPosition(Tent);
        foreach (PlayerCharacter member in world.Players)
        {
            if (member.IsDead || !world.CurrentMap.InhabitantExists(member) ||
                !PointExtensions.NeighborDirections.Contains(center - world.CurrentMap.GetInhabitantPosition(member)))
                return new PartyMemberOutsideTentResult(member);
        }
        if (world.CurrentMap.Inhabitants.Values.Any(x => x.Object is Character creature &&
                world.Players.Any(p => creature.IsHostileTo(p, world) || p.IsHostileTo(creature, world)) && x.Position.Distance(center) <= 6))
            return new InvalidTargetResult();
        return new SuccessfulActionResult();
    }
    public void Perform(Character performer, World world, EventBag eventBag)
        => RestAction.RestParty((PlayerCharacter)performer, world, eventBag, Hours, 0);
    public bool ConsumesTurn => false;
    public Dictionary<CharacterResource, int> GetActionCosts(Character performer) => new();
}