using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Items;

public interface UsableOnSelfItem
{
    public Dictionary<CharacterResource, int> UseCost { get; }
    public bool ConsumesTurn { get; }
    public int Cooldown { get; }
    public int RemainingCooldown { get; }
    public void Use(Humanoid user, World world, EventBag eventBag);
    public void AfterUsed(Humanoid user, World world, EventBag eventBag);
    public ActionResult ValidateUse(Humanoid user, World world);
    public void ReduceCooldown(EventBag eventBag);
    public void IncurCooldown(EventBag eventBag);
}