using ConsoleRoguelike.GameRules.Characters;
using ConsoleRoguelike.GameRules.Characters.Actions.Results;
using ConsoleRoguelike.GameRules.Events;
using ConsoleRoguelike.GameRules.Worlds;

namespace ConsoleRoguelike.GameRules.Items;

public interface UsableOnItemItem
{
    public Dictionary<CharacterResource, int> UseCost { get; }
    public bool ConsumesTurn { get; }
    public int Cooldown { get; }
    public int RemainingCooldown { get; }
    public void Use(Humanoid user, Item targetItem, World world, EventBag eventBag);
    public ActionResult ValidateUse(Humanoid user, Item targetItem, World world);
    public void AfterUsed(Humanoid user, Item targetItem, World world, EventBag eventBag);
    public bool ValidateTargetItem(Item item);
    public void ReduceCooldown(EventBag eventBag);
    public void IncurCooldown(EventBag eventBag);
}