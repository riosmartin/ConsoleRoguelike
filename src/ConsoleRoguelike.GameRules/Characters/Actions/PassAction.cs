using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class PassAction : CharacterAction
{
    public Dictionary<CharacterResource, int> ActionCosts { get; }

    public PassAction()
    {
        ActionCosts = new Dictionary<CharacterResource, int>();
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