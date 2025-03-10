using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public interface CharacterAction
{
    public int SpCost { get; }

    public void Perform(Character performer, GameState gameState, EventBag eventBag);
    public ActionResult Validate(Character performer, GameState gameState);
}