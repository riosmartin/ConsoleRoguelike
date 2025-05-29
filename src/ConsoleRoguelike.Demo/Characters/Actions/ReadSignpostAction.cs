using ConsoleRoguelike.Demo.Events;
using ConsoleRoguelike.Demo.Inhabitants.Signposts;
using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.Demo.Characters.Actions;

public class ReadSignpostAction : CharacterAction
{
    private const int BaseSpCost = 0;
    public Signpost Signpost { get; }

    public ReadSignpostAction(Signpost signpost)
    {
        Signpost = signpost ?? throw new ArgumentNullException(nameof(signpost));
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        eventBag.AddEvent(new CharacterReadSignpostEvent(performer, Signpost));
    }

    public ActionResult Validate(Character performer, World world)
    {
        return new SuccessfulActionResult();
    }

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int> { { CharacterResource.Sp, BaseSpCost } };
    }
}