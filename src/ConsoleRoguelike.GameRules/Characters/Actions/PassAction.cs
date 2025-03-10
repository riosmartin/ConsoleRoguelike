using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public class PassAction : CharacterAction
{
    public int SpCost => 0;

    public void Perform(Character performer, GameState gameState, EventBag eventBag)
    {
        performer.Pass(gameState, eventBag);
    }

    public ActionResult Validate(Character performer, GameState gameState)
    {
        return new SuccessfulActionResult();
    }
}