using ConsoleRoguelike.Demo.Characters.Announcements;
using ConsoleRoguelike.Demo.Events;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters.Actions;

public class AnnounceAction : CharacterAction
{
    public CrierAnnouncement Announcement { get; }
    public List<PlayerCharacter> Listeners { get; }

    public AnnounceAction(CrierAnnouncement announcement, List<PlayerCharacter> listeners)
    {
        Announcement = announcement;
        Listeners = listeners ?? throw new ArgumentNullException(nameof(listeners));
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        ((TownCrier)performer).RememberAnnouncement(Announcement, world.CurrentRound);
        eventBag.AddEvent(new CharacterAnnouncedEvent(performer, Announcement, Listeners));
        //It costs nothing, so it has to end the turn by itself.
        performer.Pass(world, eventBag);
    }

    public ActionResult Validate(Character performer, World world)
    {
        if (performer is not TownCrier)
            return new InvalidPerformerResult(performer);

        return new SuccessfulActionResult();
    }

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int>();
    }
}
