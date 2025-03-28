using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Items;

public interface UsableOnSelfItem
{
    public Dictionary<CharacterResource, int> UseCost { get; }
    public void Use(Humanoid user, World world, EventBag eventBag);
    public ActionResult ValidateUse(Humanoid user, World world);
}