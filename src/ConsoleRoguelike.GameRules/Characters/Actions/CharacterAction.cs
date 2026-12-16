using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public interface CharacterAction
{
    /// <summary>
    /// Whether performing the action ends the performer's turn. Actions that don't can be followed by others in the same turn.
    /// </summary>
    public bool ConsumesTurn { get; }
    public Dictionary<CharacterResource, int> GetActionCosts(Character performer);
    public void Perform(Character performer, World world, EventBag eventBag);
    public ActionResult Validate(Character performer, World world);
}