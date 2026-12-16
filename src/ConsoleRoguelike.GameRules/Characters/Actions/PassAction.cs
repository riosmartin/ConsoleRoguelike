using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class PassAction : CharacterAction
{
    public bool ConsumesTurn => false;

    public Dictionary<CharacterResource, int> GetActionCosts(Character performer)
    {
        return new Dictionary<CharacterResource, int>();
    }

    public void Perform(Character performer, World world, EventBag eventBag)
    {
        
        performer.Pass(world, eventBag);
    }

    public ActionResult Validate(Character performer, World world)
    {
        return new SuccessfulActionResult();
    }
}