using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Characters.Actions;

public interface CharacterAction
{
    public Dictionary<CharacterResource, int> GetActionCosts(Character performer);
    public void Perform(Character performer, World world, EventBag eventBag);
    public ActionResult Validate(Character performer, World world);
}